#version 330 core

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uViewPos;
uniform float uTime;

// 1. Luna (lumina directionala)
uniform vec3 uMoonDir;
uniform vec3 uMoonColor;

// 2. Felinarele (4 lumini punctiforme cu atenuare)
uniform vec3 uLampPos[4];
uniform float uLampIntensity[4];
uniform vec3 uLampColor;

// 3. Lanterna (lumina spot legata de camera)
uniform vec3 uSpotPos;
uniform vec3 uSpotDir;
uniform float uSpotIntensity;

// Material
uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;

out vec4 FragColor;

vec3 shade(vec3 N, vec3 V, vec3 L, vec3 light)
{
    float diff = max(dot(N, L), 0.0);
    float spec = 0.0;
    if (diff > 0.0)
    {
        vec3 H = normalize(L + V);
        spec = pow(max(dot(N, H), 0.0), 4.0 * uShininess);
    }
    return (uKd * diff * vBase + uKs * spec) * light;
}

void main()
{
    vec3 N = normalize(vNormal);
    vec3 V = normalize(uViewPos - vWorldPos);

    // Ambientala nocturna
    vec3 color = uKa * vBase * uMoonColor;

    // 1. Luna (directionala, fara atenuare)
    vec3 Lmoon = normalize(-uMoonDir);
    color += shade(N, V, Lmoon, uMoonColor);

    // 2. Felinarele (punctiforme, cu atenuare si usoara palpaire)
    for (int i = 0; i < 4; i++)
    {
        if (uLampIntensity[i] <= 0.001) continue;
        vec3 toLamp = uLampPos[i] - vWorldPos;
        float d = length(toLamp);
        vec3 L = toLamp / d;
        float att = 1.0 / (1.0 + 0.22 * d + 0.14 * d * d);
        float flicker = 0.95 + 0.05 * sin(uTime * (6.0 + float(i) * 1.7) + float(i) * 2.1);
        color += shade(N, V, L, uLampColor * (uLampIntensity[i] * flicker * att));
    }

    // 3. Lanterna (spot pe directia camerei)
    if (uSpotIntensity > 0.001)
    {
        vec3 toSpot = uSpotPos - vWorldPos;
        float d = length(toSpot);
        vec3 L = toSpot / d;
        float theta = dot(-L, normalize(uSpotDir));
        float spot = smoothstep(cos(radians(23.0)), cos(radians(14.0)), theta);
        float att = 1.0 / (1.0 + 0.05 * d + 0.012 * d * d);
        color += shade(N, V, L, vec3(1.0, 0.98, 0.92) * (uSpotIntensity * spot * att));
    }

    FragColor = vec4(color, 1.0);
}