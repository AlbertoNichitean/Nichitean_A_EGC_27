#version 330 core

in vec3 vColor;
in vec2 vUV;

uniform bool uShowUV;
uniform float uTime;
uniform vec2 uCenter;
uniform float uRadius;
uniform float uSoftness;
uniform float uFrequency;
uniform float uSpeed;
uniform vec3 uColorInside;
uniform vec3 uColorOutside;

out vec4 FragColor;

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    float d = distance(vUV, uCenter);

    // 1. Masca discului cu margine neteda (1 in interior, 0 in exterior)
    float inside = 1.0 - smoothstep(uRadius - uSoftness, uRadius + uSoftness, d);

    // 2. Unde concentrice care se propaga dinspre centru in exterior
    float wave = 0.5 + 0.5 * sin(d * uFrequency * 6.2831853 - uTime * uSpeed);

    // Combinam culoarea exterioara cu cea interioara modulata de unde
    vec3 discColor = mix(uColorOutside, uColorInside, 0.35 + 0.65 * wave);
    vec3 color = mix(uColorOutside, discColor, inside);

    FragColor = vec4(color * vColor, 1.0);
}