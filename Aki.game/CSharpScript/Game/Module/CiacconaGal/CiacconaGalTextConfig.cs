using System;
using Aki.Config;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalTextConfig
{
	public static string GetTextId(int numberId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCiacconaGalTextById.GetConfig(numberId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			CiacconaGalText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.TextId;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}
}
