using System;
using System.Collections.Generic;

public class AdditionBulletInterval(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private const int INTERVAL_SCALE_PARAMS_LEN = 2;

	private const int INTERVAL_SCALE_INDEX_BULLETROWNAME = 0;

	private const int INTERVAL_SCALE_INDEX_INTERVAL = 1;

	private readonly Dictionary<string, float> BulletIntervalMap = new Dictionary<string, float>();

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
			if (array.Length < 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Buff", BuffId);
				buffer[1] = ("参数", text);
				buffer[2] = ("参数索引", i);
				buffer[3] = ("参数数量", num);
				instance.Error((ELogModule)110, (ELogAuthor)21, "参数数量不足, 需要2个", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				string key = array[0];
				float value = float.Parse(array[1]);
				BulletIntervalMap[key] = value;
			}
		}
	}

	public float GetBulletInterval(string bulletRowName)
	{
		float valueOrDefault = BulletIntervalMap.GetValueOrDefault(bulletRowName, 0f);
		int stackCount = Buff.StackCount;
		return valueOrDefault * (float)stackCount;
	}
}
