using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public class IEmotionConfigInfo : IEmotionBubbleConfig
{
	public string EmotionName = string.Empty;

	public List<int> TagList = new List<int>();
}
