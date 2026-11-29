#version 330 core

in vec3 vColor;
in vec2 vUV;

uniform bool uShowUV;

uniform float uHourAngle;
uniform float uMinuteAngle;
uniform float uSecondAngle;

uniform vec3 uFaceColor;
uniform vec3 uRimColor;
uniform vec3 uMarkColor;
uniform vec3 uSecondColor;

uniform float uRimWidth;
uniform float uTickLength;
uniform int uShowSeconds;

out vec4 FragColor;

const float PI = 3.14159265359;
const float TWO_PI = 6.28318530718;

float sdSegment(vec2 p, vec2 a, vec2 b)
{
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    vec2 p = (vUV - 0.5) * 2.0;
    float r = length(p);
    float aa = max(fwidth(r), 0.0025);

    float outerR = 0.94;
    float alpha = 1.0 - smoothstep(outerR - aa, outerR + aa, r);
    if (alpha <= 0.001)
        discard;

    float innerRimR = outerR - uRimWidth;
    float dialR = innerRimR - 0.015;

    float rimShade = 0.86 + 0.14 * cos((r - 0.5 * (innerRimR + outerR)) / max(uRimWidth, 0.001) * PI);
    vec3 rimCol = uRimColor * rimShade;
    vec3 faceCol = uFaceColor * (1.0 - 0.06 * smoothstep(0.0, dialR, r));

    vec3 color = faceCol;
    float innerBorder = smoothstep(dialR - aa, dialR + aa, r);
    color = mix(color, uMarkColor, innerBorder);

    float inRim = smoothstep(innerRimR - aa, innerRimR + aa, r);
    color = mix(color, rimCol, inRim);

    float angle = mod(atan(p.x, p.y), TWO_PI);
    float step60 = TWO_PI / 60.0;
    float idx = mod(floor(angle / step60 + 0.5), 60.0);
    float tickAngle = idx * step60;

    vec2 tDir = vec2(sin(tickAngle), cos(tickAngle));
    vec2 tPerp = vec2(cos(tickAngle), -sin(tickAngle));
    vec2 tp = vec2(dot(p, tPerp), dot(p, tDir));

    bool isHour = mod(idx, 5.0) < 0.5;
    float rOuter = dialR - 0.032;
    float baseLen = isHour ? 0.13 : 0.062;
    float rInner = rOuter - baseLen * uTickLength;
    float halfW = isHour ? 0.014 : 0.0055;

    float midY = 0.5 * (rInner + rOuter);
    float halfH = 0.5 * (rOuter - rInner);
    vec2 dBox = abs(vec2(tp.x, tp.y - midY)) - vec2(halfW, halfH);
    float tickDist = length(max(dBox, 0.0)) + min(max(dBox.x, dBox.y), 0.0);
    float tickMask = 1.0 - smoothstep(-aa, aa, tickDist);
    color = mix(color, uMarkColor, tickMask);

    vec2 dHour = vec2(sin(uHourAngle), cos(uHourAngle));
    vec2 dMin  = vec2(sin(uMinuteAngle), cos(uMinuteAngle));
    vec2 dSec  = vec2(sin(uSecondAngle), cos(uSecondAngle));

    vec2 shadowOffset = vec2(0.012, -0.015);
    vec2 ps = p - shadowOffset;

    float shHour = 1.0 - smoothstep(0.022 - aa, 0.022 + aa, sdSegment(ps, -0.07 * dHour, 0.44 * dHour));
    float shMin  = 1.0 - smoothstep(0.014 - aa, 0.014 + aa, sdSegment(ps, -0.09 * dMin,  0.68 * dMin));
    float shadow = max(shHour, shMin);
    if (uShowSeconds == 1)
    {
        float shSec = 1.0 - smoothstep(0.0055 - aa, 0.0055 + aa, sdSegment(ps, -0.14 * dSec, 0.74 * dSec));
        shadow = max(shadow, shSec);
    }
    color = mix(color, vec3(0.0), shadow * 0.22);

    float hourMask = 1.0 - smoothstep(0.022 - aa, 0.022 + aa, sdSegment(p, -0.07 * dHour, 0.44 * dHour));
    color = mix(color, uMarkColor, hourMask);

    float minMask = 1.0 - smoothstep(0.014 - aa, 0.014 + aa, sdSegment(p, -0.09 * dMin, 0.68 * dMin));
    color = mix(color, uMarkColor, minMask);

    if (uShowSeconds == 1)
    {
        float secLine = 1.0 - smoothstep(0.0055 - aa, 0.0055 + aa, sdSegment(p, -0.14 * dSec, 0.74 * dSec));
        float secTail = 1.0 - smoothstep(0.015 - aa, 0.015 + aa, length(p + 0.11 * dSec));
        float secPin  = 1.0 - smoothstep(0.026 - aa, 0.026 + aa, r);
        float secMask = max(max(secLine, secTail), secPin);
        color = mix(color, uSecondColor, secMask);
    }
    else
    {
        float pinMask = 1.0 - smoothstep(0.030 - aa, 0.030 + aa, r);
        color = mix(color, uMarkColor, pinMask);
    }

    FragColor = vec4(color * vColor, alpha);
}