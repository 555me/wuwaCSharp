using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Inventory;

public class TItemConfig
{
	private readonly object _value;

	public int[] ShowTypes
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (_value is ItemInfo val)
			{
				return val.GetShowTypesArray();
			}
			if (_value is PreviewItem val2)
			{
				return val2.GetShowTypesArray();
			}
			return Array.Empty<int>();
		}
	}

	public Dictionary<int, int> Parameters
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (_value is ItemInfo val)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				for (int i = 0; i < val.ParametersLength; i++)
				{
					Nullable val2 = val.Parameters(i);
					if (val2.HasValue)
					{
						DicIntInt value = val2.Value;
						int key = value.Key;
						value = val2.Value;
						dictionary[key] = value.Value;
					}
				}
				return dictionary;
			}
			return new Dictionary<int, int>();
		}
	}

	private TItemConfig(object value)
	{
		_value = value;
	}

	public static implicit operator TItemConfig(AbyssItem value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(BackgroundCard value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(CalabashSkin value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(FlySkinConfig value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(ItemInfo value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(PhantomBattleBadge value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(PhantomBattleCard value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(PhantomItem value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(PlayerHeadRe value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(PreviewItem value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(RogueCurrency value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(RogueResCurrency value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(RoleInfo value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(RoleSkin value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(WeaponConf value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(WeaponSkin value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public static implicit operator TItemConfig(Ornament value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemConfig(value);
	}

	public bool Is<T>()
	{
		return _value is T;
	}

	public T? As<T>() where T : struct
	{
		object value = _value;
		if (!(value is T))
		{
			return null;
		}
		return (T)value;
	}

	public T? AsClass<T>() where T : class
	{
		return _value as T;
	}
}
