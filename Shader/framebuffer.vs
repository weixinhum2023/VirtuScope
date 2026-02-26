#version 330 core
layout (location = 0) in vec3 aPos;			// 位置变量的属性位置值为 0 

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;
uniform vec3 viewPos;

void main()
{
	gl_Position = projection * view * model * vec4(aPos, 1.0f);//将世界坐标系转换到裁剪坐标系以供后续处理显示
}