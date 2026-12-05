using System;
using System.Collections.Generic;

public class AdditionBulletSize(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private const int SIZE_SCALE_PARAMS_LEN = 4;

	private const int SIZE_SCALE_INDEX_BULLETROWNAME = 0;

	private const int SIZE_SCALE_INDEX_X = 1;

	private const int SIZE_SCALE_INDEX_Y = 2;

	private const int SIZE_SCALE_INDEX_Z = 3;

	private readonly Dictionary<string, int> BulletScaleMap = new Dictionary<string, int>();

	private readonly List<float> ScaleArray = new List<float>();

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		int num = extraEffectParameters_?.Length ?? 0;
		for (int i = 0; i < num; i++)
		{
			string text = extraEffectParameters_[i];
			string[] array = text.Split('#');
			if (array.Length < 4)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Buff", BuffId);
				buffer[1] = ("参数", text);
				buffer[2] = ("参数索引", i);
				buffer[3] = ("参数数量", num);
				instance.Error((ELogModule)110, (ELogAuthor)21, "参数数量不足, 需要4个", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				string key = array[0];
				float item = float.Parse(array[1]);
				float item2 = float.Parse(array[2]);
				float item3 = float.Parse(array[3]);
				BulletScaleMap[key] = i * 3;
				ScaleArray.Add(item);
				ScaleArray.Add(item2);
				ScaleArray.Add(item3);
			}
		}
	}

	public (float, float, float)? GetBulletSizeScale(string bulletRowName)
	{
		if (!BulletScaleMap.TryGetValue(bulletRowName, out var value) || value < 0)
		{
			return null;
		}
		if (value >= ScaleArray.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Buff", BuffId);
			buffer[1] = ("参数索引", value);
			buffer[2] = ("参数数量", ScaleArray.Count);
			buffer[3] = ("子弹ID", bulletRowName);
			instance.Error((ELogModule)110, (ELogAuthor)21, "获取到的索引超过了参数数量", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int stackCount = Buff.StackCount;
		return (ScaleArray[value] * (float)stackCount, ScaleArray[value + 1] * (float)stackCount, ScaleArray[value + 2] * (float)stackCount);
	}
}
