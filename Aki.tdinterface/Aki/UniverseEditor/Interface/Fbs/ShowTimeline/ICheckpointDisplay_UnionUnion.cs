using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class ICheckpointDisplay_UnionUnion
{
	public ICheckpointDisplay_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckpointDisplay_UnionUnion()
	{
		Type = ICheckpointDisplay_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckpointDisplayT AsICheckpointDisplay()
	{
		return As<ICheckpointDisplayT>();
	}

	public static ICheckpointDisplay_UnionUnion FromICheckpointDisplay(ICheckpointDisplayT _icheckpointdisplay)
	{
		return new ICheckpointDisplay_UnionUnion
		{
			Type = ICheckpointDisplay_Union.ICheckpointDisplay,
			Value = _icheckpointdisplay
		};
	}

	public ICheckpointDisplayRoleT AsICheckpointDisplayRole()
	{
		return As<ICheckpointDisplayRoleT>();
	}

	public static ICheckpointDisplay_UnionUnion FromICheckpointDisplayRole(ICheckpointDisplayRoleT _icheckpointdisplayrole)
	{
		return new ICheckpointDisplay_UnionUnion
		{
			Type = ICheckpointDisplay_Union.ICheckpointDisplayRole,
			Value = _icheckpointdisplayrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckpointDisplay_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckpointDisplay_Union.ICheckpointDisplay => ICheckpointDisplay.Pack(builder, _o.AsICheckpointDisplay()).Value, 
			ICheckpointDisplay_Union.ICheckpointDisplayRole => ICheckpointDisplayRole.Pack(builder, _o.AsICheckpointDisplayRole()).Value, 
			_ => 0, 
		};
	}
}
