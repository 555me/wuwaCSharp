using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterNpcInteractConfigBase_UnionUnion
{
	public IMonsterNpcInteractConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IMonsterNpcInteractConfigBase_UnionUnion()
	{
		Type = IMonsterNpcInteractConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterNpcInteractConfigBaseT AsIMonsterNpcInteractConfigBase()
	{
		return As<IMonsterNpcInteractConfigBaseT>();
	}

	public static IMonsterNpcInteractConfigBase_UnionUnion FromIMonsterNpcInteractConfigBase(IMonsterNpcInteractConfigBaseT _imonsternpcinteractconfigbase)
	{
		return new IMonsterNpcInteractConfigBase_UnionUnion
		{
			Type = IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractConfigBase,
			Value = _imonsternpcinteractconfigbase
		};
	}

	public IMonsterNpcInteractTriggerHookT AsIMonsterNpcInteractTriggerHook()
	{
		return As<IMonsterNpcInteractTriggerHookT>();
	}

	public static IMonsterNpcInteractConfigBase_UnionUnion FromIMonsterNpcInteractTriggerHook(IMonsterNpcInteractTriggerHookT _imonsternpcinteracttriggerhook)
	{
		return new IMonsterNpcInteractConfigBase_UnionUnion
		{
			Type = IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractTriggerHook,
			Value = _imonsternpcinteracttriggerhook
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMonsterNpcInteractConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractConfigBase => IMonsterNpcInteractConfigBase.Pack(builder, _o.AsIMonsterNpcInteractConfigBase()).Value, 
			IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractTriggerHook => IMonsterNpcInteractTriggerHook.Pack(builder, _o.AsIMonsterNpcInteractTriggerHook()).Value, 
			_ => 0, 
		};
	}
}
