// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// RetroFX HLSL conversion; CRT warp/scanline and VHS relationships informed by
// devkcud/VesperaFX include/crt.gdshaderinc (commit in docs/source-lock.json).
#ifdef OPENGL
#define PS_PROFILE ps_3_0
#else
#define PS_PROFILE ps_4_0_level_9_1
#endif
texture Texture;
sampler TextureSampler = sampler_state { Texture = <Texture>; };
float2 Resolution;
float Time;
float Mode;
float Strength;
float PixelSize;
float Levels;
float Curvature;
float4 Sample(float2 uv) { return tex2D(TextureSampler, uv); }
float Bayer(float2 p) {
    float2 a = fmod(floor(p), 2);
    float2 b = fmod(floor(p / 2), 2);
    float lo = 2 * a.x + 3 * a.y - 4 * a.x * a.y;
    float hi = 2 * b.x + 3 * b.y - 4 * b.x * b.y;
    return (lo * 4 + hi + .5) / 16;
}
float4 Main(float2 uv : TEXCOORD0, float4 tint : COLOR0) : COLOR0 {
    float2 original = uv;
    if (Mode < .5) uv = floor(uv * Resolution / max(1, PixelSize)) * max(1, PixelSize) / Resolution;
    if (abs(Mode - 4) < .5 || abs(Mode - 8) < .5) {
        float2 c = uv - .5;
        uv = c * (1 + Curvature * dot(c,c)) + .5;
        if (any(uv < 0) || any(uv > 1)) return 0;
    }
    if (abs(Mode - 7) < .5) uv.x += sin(uv.y * Resolution.y * .1 + Time * 12) * 5 * Strength / Resolution.x;
    float4 c = Sample(uv);
    if (abs(Mode - 1) < .5) {
        float l = dot(c.rgb, float3(.299,.587,.114));
        c.rgb = floor(l * 4) / 4 * float3(.7,1,.8);
    }
    if (abs(Mode - 2) < .5) c.rgb += (Bayer(uv * Resolution) - .5) / max(1,Levels-1);
    if (abs(Mode - 2) < .5 || abs(Mode - 3) < .5 || abs(Mode - 9) < .5) c.rgb = floor(c.rgb * max(1,Levels-1) + .5) / max(1,Levels-1);
    if (abs(Mode - 4) < .5 || abs(Mode - 5) < .5) c.rgb *= lerp(1-Strength,1,step(1,fmod(floor(original.y * Resolution.y),2)));
    if (abs(Mode - 6) < .5 || abs(Mode - 7) < .5) {
        float off = max(1,floor(Strength*12)) / Resolution.x;
        c.r = Sample(uv+float2(off,0)).r; c.b = Sample(uv-float2(off,0)).b;
    }
    if (abs(Mode - 10) < .5) { float2 d = original-.5; c.rgb *= 1 - Strength * dot(d,d) * 2; }
    if (abs(Mode - 11) < .5) {
        float2 px=1/Resolution;
        c.rgb += (c.rgb*4 - Sample(uv+float2(px.x,0)).rgb - Sample(uv-float2(px.x,0)).rgb - Sample(uv+float2(0,px.y)).rgb - Sample(uv-float2(0,px.y)).rgb)*Strength;
    }
    return float4(saturate(c.rgb),c.a)*tint;
}
technique RetroPostProcess { pass P0 { PixelShader = compile PS_PROFILE Main(); } }
