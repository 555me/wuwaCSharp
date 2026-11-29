using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class FullScreenEffectHandle(long uniqueId, string niagaraPath)
{
	public readonly long UniqueId = uniqueId;

	public readonly string NiagaraPath = niagaraPath;

	private readonly Dictionary<string, float> FloatParameterMap = new Dictionary<string, float>();

	public void SetFloatParameter(string key, float value)
	{
		FloatParameterMap[key] = value;
		EventSystem.Instance.Emit(EEventName.OnChangeFullScreenNiagaraFloatParameter, UniqueId, key, value);
	}

	public IReadOnlyDictionary<string, float> GetFloatParameterMap()
	{
		return FloatParameterMap;
	}
}
