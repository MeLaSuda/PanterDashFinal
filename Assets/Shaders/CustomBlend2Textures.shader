Shader "My Shaders/CustomBlend2Textures" {
    Properties {
    	_Blend("Blend",Range(0,1)) = 0.5
        _MainTex ("Texture 1", 2D) = "" 
        _Texture2 ("Texture 2", 2D) = "" 

    }

Category 
{
	Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
	Blend SrcAlpha OneMinusSrcAlpha
	Cull Off Lighting Off ZWrite Off 
	
	BindChannels {
		Bind "Color", color
		Bind "Vertex", vertex
		Bind "TexCoord", texcoord
	}

	SubShader
	{
		Pass 
		{

        	SetTexture [_MainTex] 
            SetTexture [_Texture2] 
            {
            	ConstantColor (0,0,0, [_Blend])
                Combine texture Lerp(constant) previous
             }
         }
     }
   }	
} 