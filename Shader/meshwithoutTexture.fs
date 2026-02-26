#version 330 core
out vec4 FragColor;

in vec3 Normal;  //法线
in vec3 FragPos; //片元的世界坐标

uniform vec3 lightDir;  //光源方向
uniform vec3 lightColor;
uniform vec3 diffuseColor;
uniform vec3 viewPos;
//传入反射光强度
uniform int shininess;

void main()
{
	 // ambient
    float ambientStrength = 0.1;
    vec3 ambient = ambientStrength * lightColor;

	 // diffuse 
    vec3 norm = normalize(Normal);//将法向量转换为单位向量
	vec3 mlightDir = normalize(-lightDir); //光源方向
	float diff = abs(dot(norm, mlightDir)); //计算光照强度
	vec3 diffuse = diff * lightColor; //得到漫反射光的颜色,这里我们假设光的颜色是白色的

	// 高光强度
	float specularStrength = 0.5;
	vec3 viewDir = normalize(viewPos - FragPos);
	vec3 reflectDir = reflect(-mlightDir, norm);
	float spec = pow(max(dot(viewDir, reflectDir), 0.0), shininess);
	vec3 specular = specularStrength * spec * lightColor;


	// 计算环境光、漫反射光、高光的颜色
	vec3 result = (ambient + diffuse) * diffuseColor;
	FragColor = vec4(result, 1.0);
	//vec3 result = (ambient + diffuse) * diffuseColor;
	//FragColor = vec4(result, 1.0);

	//vec3 result = (ambient + diffuse) * diffuseColor;
    //FragColor = vec4(result, 1.0);

}