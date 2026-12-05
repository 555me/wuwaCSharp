using Aki.Config;

namespace CSharpScript.Game.Module.Inventory;

public class TItemQualityConfig
{
	private readonly object _value;

	public string? TextColor
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.TextColor;
			}
			if (_value is QualityInfo val2)
			{
				return val2.TextColor;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.TextColor;
			}
			return null;
		}
	}

	public string? AcquireQualityTexPath
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.AcquireQualityTexPath;
			}
			if (_value is QualityInfo val2)
			{
				return val2.AcquireQualityTexPath;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.AcquireQualityTexPath;
			}
			return null;
		}
	}

	public string? AcquireQualitySpritePath
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.AcquireQualitySpritePath;
			}
			if (_value is QualityInfo val2)
			{
				return val2.AcquireQualitySpritePath;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.AcquireQualitySpritePath;
			}
			return null;
		}
	}

	public int? Id
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.Id;
			}
			if (_value is QualityInfo val2)
			{
				return val2.Id;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.Id;
			}
			return null;
		}
	}

	public string? AcquireNewItemQualityTexPath
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.AcquireNewItemQualityTexPath;
			}
			if (_value is QualityInfo val2)
			{
				return val2.AcquireNewItemQualityTexPath;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.AcquireNewItemQualityTexPath;
			}
			return null;
		}
	}

	public string? TextureAcquireFlow
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.TextureAcquireFlow;
			}
			if (_value is QualityInfo val2)
			{
				return val2.TextureAcquireFlow;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.TextureAcquireFlow;
			}
			return null;
		}
	}

	public string? TextureAcquireBg
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_value is AbyssQuality val)
			{
				return val.TextureAcquireBg;
			}
			if (_value is QualityInfo val2)
			{
				return val2.TextureAcquireBg;
			}
			if (_value is HonamiStoryItemQuality val3)
			{
				return val3.TextureAcquireBg;
			}
			return null;
		}
	}

	private TItemQualityConfig(object value)
	{
		_value = value;
	}

	public static implicit operator TItemQualityConfig(AbyssQuality value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemQualityConfig(value);
	}

	public static implicit operator TItemQualityConfig(QualityInfo value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemQualityConfig(value);
	}

	public static implicit operator TItemQualityConfig(HonamiStoryItemQuality value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new TItemQualityConfig(value);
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

	public T AsClass<T>() where T : class
	{
		return _value as T;
	}
}
