#version 330 core
out vec4 FragColor;

in vec2 TexCoords;
in vec3 Normal;  //法线

uniform sampler2D texture_diffuse1;
uniform vec3 viewPos;
//添加颜色信息
uniform vec3 objectColor;

void main()
{    
    FragColor = texture(texture_diffuse1, TexCoords);
    FragColor = FragColor*vec4(objectColor, 1.0);
}