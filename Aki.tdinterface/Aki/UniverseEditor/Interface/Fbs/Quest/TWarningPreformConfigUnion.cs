using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TWarningPreformConfigUnion
{
	public TWarningPreformConfig Type { get; set; }

	public object Value { get; set; }

	public TWarningPreformConfigUnion()
	{
		Type = TWarningPreformConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWarningPreformActivateStateRecordEntityT AsIWarningPreformActivateStateRecordEntity()
	{
		return As<IWarningPreformActivateStateRecordEntityT>();
	}

	public static TWarningPreformConfigUnion FromIWarningPreformActivateStateRecordEntity(IWarningPreformActivateStateRecordEntityT _iwarningpreformactivatestaterecordentity)
	{
		return new TWarningPreformConfigUnion
		{
			Type = TWarningPreformConfig.IWarningPreformActivateStateRecordEntity,
			Value = _iwarningpreformactivatestaterecordentity
		};
	}

	public IWarningPreformFadeInScreenT AsIWarningPreformFadeInScreen()
	{
		return As<IWarningPreformFadeInScreenT>();
	}

	public static TWarningPreformConfigUnion FromIWarningPreformFadeInScreen(IWarningPreformFadeInScreenT _iwarningpreformfadeinscreen)
	{
		return new TWarningPreformConfigUnion
		{
			Type = TWarningPreformConfig.IWarningPreformFadeInScreen,
			Value = _iwarningpreformfadeinscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWarningPreformConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWarningPreformConfig.IWarningPreformActivateStateRecordEntity => IWarningPreformActivateStateRecordEntity.Pack(builder, _o.AsIWarningPreformActivateStateRecordEntity()).Value, 
			TWarningPreformConfig.IWarningPreformFadeInScreen => IWarningPreformFadeInScreen.Pack(builder, _o.AsIWarningPreformFadeInScreen()).Value, 
			_ => 0, 
		};
	}
}
