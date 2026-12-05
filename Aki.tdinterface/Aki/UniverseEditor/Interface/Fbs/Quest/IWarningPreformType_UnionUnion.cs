using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWarningPreformType_UnionUnion
{
	public IWarningPreformType_Union Type { get; set; }

	public object Value { get; set; }

	public IWarningPreformType_UnionUnion()
	{
		Type = IWarningPreformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWarningPreformTypeT AsIWarningPreformType()
	{
		return As<IWarningPreformTypeT>();
	}

	public static IWarningPreformType_UnionUnion FromIWarningPreformType(IWarningPreformTypeT _iwarningpreformtype)
	{
		return new IWarningPreformType_UnionUnion
		{
			Type = IWarningPreformType_Union.IWarningPreformType,
			Value = _iwarningpreformtype
		};
	}

	public IWarningPreformFadeInScreenT AsIWarningPreformFadeInScreen()
	{
		return As<IWarningPreformFadeInScreenT>();
	}

	public static IWarningPreformType_UnionUnion FromIWarningPreformFadeInScreen(IWarningPreformFadeInScreenT _iwarningpreformfadeinscreen)
	{
		return new IWarningPreformType_UnionUnion
		{
			Type = IWarningPreformType_Union.IWarningPreformFadeInScreen,
			Value = _iwarningpreformfadeinscreen
		};
	}

	public IWarningPreformActivateStateRecordEntityT AsIWarningPreformActivateStateRecordEntity()
	{
		return As<IWarningPreformActivateStateRecordEntityT>();
	}

	public static IWarningPreformType_UnionUnion FromIWarningPreformActivateStateRecordEntity(IWarningPreformActivateStateRecordEntityT _iwarningpreformactivatestaterecordentity)
	{
		return new IWarningPreformType_UnionUnion
		{
			Type = IWarningPreformType_Union.IWarningPreformActivateStateRecordEntity,
			Value = _iwarningpreformactivatestaterecordentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWarningPreformType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWarningPreformType_Union.IWarningPreformType => IWarningPreformType.Pack(builder, _o.AsIWarningPreformType()).Value, 
			IWarningPreformType_Union.IWarningPreformFadeInScreen => IWarningPreformFadeInScreen.Pack(builder, _o.AsIWarningPreformFadeInScreen()).Value, 
			IWarningPreformType_Union.IWarningPreformActivateStateRecordEntity => IWarningPreformActivateStateRecordEntity.Pack(builder, _o.AsIWarningPreformActivateStateRecordEntity()).Value, 
			_ => 0, 
		};
	}
}
