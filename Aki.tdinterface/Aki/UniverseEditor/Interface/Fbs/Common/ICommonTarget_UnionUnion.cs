using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class ICommonTarget_UnionUnion
{
	public ICommonTarget_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonTarget_UnionUnion()
	{
		Type = ICommonTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonTargetT AsICommonTarget()
	{
		return As<ICommonTargetT>();
	}

	public static ICommonTarget_UnionUnion FromICommonTarget(ICommonTargetT _icommontarget)
	{
		return new ICommonTarget_UnionUnion
		{
			Type = ICommonTarget_Union.ICommonTarget,
			Value = _icommontarget
		};
	}

	public IPlayerTargetT AsIPlayerTarget()
	{
		return As<IPlayerTargetT>();
	}

	public static ICommonTarget_UnionUnion FromIPlayerTarget(IPlayerTargetT _iplayertarget)
	{
		return new ICommonTarget_UnionUnion
		{
			Type = ICommonTarget_Union.IPlayerTarget,
			Value = _iplayertarget
		};
	}

	public IAssistCharacterTargetT AsIAssistCharacterTarget()
	{
		return As<IAssistCharacterTargetT>();
	}

	public static ICommonTarget_UnionUnion FromIAssistCharacterTarget(IAssistCharacterTargetT _iassistcharactertarget)
	{
		return new ICommonTarget_UnionUnion
		{
			Type = ICommonTarget_Union.IAssistCharacterTarget,
			Value = _iassistcharactertarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonTarget_Union.ICommonTarget => ICommonTarget.Pack(builder, _o.AsICommonTarget()).Value, 
			ICommonTarget_Union.IPlayerTarget => IPlayerTarget.Pack(builder, _o.AsIPlayerTarget()).Value, 
			ICommonTarget_Union.IAssistCharacterTarget => IAssistCharacterTarget.Pack(builder, _o.AsIAssistCharacterTarget()).Value, 
			_ => 0, 
		};
	}
}
