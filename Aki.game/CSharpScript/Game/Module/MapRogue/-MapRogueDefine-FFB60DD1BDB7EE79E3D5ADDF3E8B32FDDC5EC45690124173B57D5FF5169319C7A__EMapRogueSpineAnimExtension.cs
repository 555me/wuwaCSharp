namespace CSharpScript.Game.Module.MapRogue;

internal static class _003CMapRogueDefine_003EFFB60DD1BDB7EE79E3D5ADDF3E8B32FDDC5EC45690124173B57D5FF5169319C7A__EMapRogueSpineAnimExtension
{
	public static string ToAnimString(this EMapRogueSpineAnim anim)
	{
		return anim switch
		{
			EMapRogueSpineAnim.Idle => "Idle", 
			EMapRogueSpineAnim.Move => "Run", 
			EMapRogueSpineAnim.Cheer => "Cheer", 
			EMapRogueSpineAnim.Fight => "Fight", 
			_ => "Idle", 
		};
	}
}
