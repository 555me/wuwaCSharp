using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TSyncBlockContextUnion
{
	public TSyncBlockContext Type { get; set; }

	public object Value { get; set; }

	public TSyncBlockContextUnion()
	{
		Type = TSyncBlockContext.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlaySyncBlockContextT AsILevelPlaySyncBlockContext()
	{
		return As<ILevelPlaySyncBlockContextT>();
	}

	public static TSyncBlockContextUnion FromILevelPlaySyncBlockContext(ILevelPlaySyncBlockContextT _ilevelplaysyncblockcontext)
	{
		return new TSyncBlockContextUnion
		{
			Type = TSyncBlockContext.ILevelPlaySyncBlockContext,
			Value = _ilevelplaysyncblockcontext
		};
	}

	public IQuestSyncBlockContextT AsIQuestSyncBlockContext()
	{
		return As<IQuestSyncBlockContextT>();
	}

	public static TSyncBlockContextUnion FromIQuestSyncBlockContext(IQuestSyncBlockContextT _iquestsyncblockcontext)
	{
		return new TSyncBlockContextUnion
		{
			Type = TSyncBlockContext.IQuestSyncBlockContext,
			Value = _iquestsyncblockcontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSyncBlockContextUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSyncBlockContext.ILevelPlaySyncBlockContext => ILevelPlaySyncBlockContext.Pack(builder, _o.AsILevelPlaySyncBlockContext()).Value, 
			TSyncBlockContext.IQuestSyncBlockContext => IQuestSyncBlockContext.Pack(builder, _o.AsIQuestSyncBlockContext()).Value, 
			_ => 0, 
		};
	}
}
