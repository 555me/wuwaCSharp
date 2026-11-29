using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ISyncBlockContext_UnionUnion
{
	public ISyncBlockContext_Union Type { get; set; }

	public object Value { get; set; }

	public ISyncBlockContext_UnionUnion()
	{
		Type = ISyncBlockContext_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISyncBlockContextT AsISyncBlockContext()
	{
		return As<ISyncBlockContextT>();
	}

	public static ISyncBlockContext_UnionUnion FromISyncBlockContext(ISyncBlockContextT _isyncblockcontext)
	{
		return new ISyncBlockContext_UnionUnion
		{
			Type = ISyncBlockContext_Union.ISyncBlockContext,
			Value = _isyncblockcontext
		};
	}

	public ILevelPlaySyncBlockContextT AsILevelPlaySyncBlockContext()
	{
		return As<ILevelPlaySyncBlockContextT>();
	}

	public static ISyncBlockContext_UnionUnion FromILevelPlaySyncBlockContext(ILevelPlaySyncBlockContextT _ilevelplaysyncblockcontext)
	{
		return new ISyncBlockContext_UnionUnion
		{
			Type = ISyncBlockContext_Union.ILevelPlaySyncBlockContext,
			Value = _ilevelplaysyncblockcontext
		};
	}

	public IQuestSyncBlockContextT AsIQuestSyncBlockContext()
	{
		return As<IQuestSyncBlockContextT>();
	}

	public static ISyncBlockContext_UnionUnion FromIQuestSyncBlockContext(IQuestSyncBlockContextT _iquestsyncblockcontext)
	{
		return new ISyncBlockContext_UnionUnion
		{
			Type = ISyncBlockContext_Union.IQuestSyncBlockContext,
			Value = _iquestsyncblockcontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISyncBlockContext_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISyncBlockContext_Union.ISyncBlockContext => ISyncBlockContext.Pack(builder, _o.AsISyncBlockContext()).Value, 
			ISyncBlockContext_Union.ILevelPlaySyncBlockContext => ILevelPlaySyncBlockContext.Pack(builder, _o.AsILevelPlaySyncBlockContext()).Value, 
			ISyncBlockContext_Union.IQuestSyncBlockContext => IQuestSyncBlockContext.Pack(builder, _o.AsIQuestSyncBlockContext()).Value, 
			_ => 0, 
		};
	}
}
