#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float uTime;
uniform vec2 uResolution;

out vec4 finalColor;

vec2 curveUV(vec2 uv)
{
    // Porta UV in [-1, 1]
    vec2 centered = uv * 2.0 - 1.0;
    vec2 offset = centered.yx / vec2(5.5, 4.0);
    centered = centered + centered * offset * offset;
    return centered * 0.5 + 0.5;
}

void main()
{
    vec2 uv = curveUV(fragTexCoord);

    // Fuori dal tubo CRT -> nero
    if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
    {
        finalColor = vec4(0.0, 0.0, 0.0, 1.0);
        return;
    }

    vec3 texColor = texture(texture0, uv).rgb * colDiffuse.rgb;

    // Scanline orizzontali
    float scanline = sin(uv.y * uResolution.y * 1.5) * 0.08;
    texColor -= scanline;

    // Lieve tremolio / sfarfallio del tubo
    float flicker = 1.0 + sin(uTime * 50.0) * 0.01;
    texColor *= flicker;

    // Vignettatura ai bordi
    vec2 vigUV = uv * (1.0 - uv.yx);
    float vig = pow(vigUV.x * vigUV.y * 15.0, 0.25);
    texColor *= clamp(vig, 0.0, 1.0);

    finalColor = vec4(max(texColor, vec3(0.0)), 1.0);
}