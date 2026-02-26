#version 330 core
out vec4 FragColor;

in vec3 Normal;  //法线
in vec3 FragPos; //片元的世界坐标

uniform vec3 lightDir;  //第一个光源为平行光源，给一个方向
uniform vec3 lightPos;  //第二个光源为点光源，给一个位置
uniform vec3 lightColor;
uniform vec3 diffuseColor;
uniform vec3 viewPos;
//传入反射光强度
uniform int shininess;
uniform float lightStrength;
void main()
{
	 // ambient
    float ambientStrength = 0.1;
    vec3 ambient = ambientStrength * lightColor;

	 // 平行光漫反射
    vec3 norm = normalize(Normal);//将法向量转换为单位向量
	vec3 mlightDir = normalize(-lightDir); //光源方向
	float diff = abs(dot(norm, mlightDir)); //计算光照强度
	vec3 diffuse = diff * lightColor; //得到漫反射光的颜色,这里我们假设光的颜色是白色的

	// 点光源漫反射
	vec3 lightDir = normalize(lightPos - FragPos);
	float diff2 = abs(dot(norm, lightDir));
	vec3 diffuse2 = diff2 * lightColor * 0.1 * lightStrength;

	// 高光强度
	float specularStrength = 0.5;
	vec3 viewDir = normalize(viewPos - FragPos);
	vec3 reflectDir = reflect(-lightDir, norm);
	float spec = pow(max(dot(viewDir, reflectDir), 0.0), shininess);
	vec3 specular = specularStrength * spec * lightColor;


	// 计算环境光、漫反射光、高光的颜色
	vec3 result = (ambient + diffuse + diffuse2) * diffuseColor;
	FragColor = vec4(result, 1.0);
	//vec3 result = (ambient + diffuse) * diffuseColor;
	//FragColor = vec4(result, 1.0);

	//vec3 result = (ambient + diffuse) * diffuseColor;
    //FragColor = vec4(result, 1.0);

}