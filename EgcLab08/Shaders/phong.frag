#version 330 core

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uLightPos;
uniform vec3 uLightColor;
uniform vec3 uViewPos;
uniform vec3 uAttenuation;
uniform bool uBlinn;

uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;

out vec4 FragColor;

void main()
{
    vec3 N = normalize(vNormal);
    vec3 L = normalize(uLightPos - vWorldPos);
    vec3 V = normalize(uViewPos - vWorldPos);

    float diffuse = max(dot(N, L), 0.0);
    float specular = 0.0;
    if (diffuse > 0.0)
    {
        specular = uBlinn
            ? pow(max(dot(N, normalize(L + V)), 0.0), 4.0 * uShininess)
            : pow(max(dot(reflect(-L, N), V), 0.0), uShininess);
    }

    float d = length(uLightPos - vWorldPos);
    float attenuation = 1.0 / (uAttenuation.x + uAttenuation.y * d + uAttenuation.z * d * d);

    vec3 color = uKa * vBase
               + attenuation * (uKd * diffuse * vBase + uKs * specular) * uLightColor;

    FragColor = vec4(color, 1.0);
}