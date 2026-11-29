using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterPatrolState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterPatrolState GetRootAsIEnterPatrolState(ByteBuffer _bb)
	{
		return GetRootAsIEnterPatrolState(_bb, default);
	}

	public static IEnterPatrolState GetRootAsIEnterPatrolState(ByteBuffer _bb, IEnterPatrolState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterPatrolState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIEnterPatrolState(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IEnterPatrolState> EndIEnterPatrolState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterPatrolState>(builder.EndTable());
	}

	public IEnterPatrolStateT UnPack()
	{
		IEnterPatrolStateT enterPatrolStateT = new IEnterPatrolStateT();
		UnPackTo(enterPatrolStateT);
		return enterPatrolStateT;
	}

	public void UnPackTo(IEnterPatrolStateT _o)
	{
	}

	public static Offset<IEnterPatrolState> Pack(FlatBufferBuilder builder, IEnterPatrolStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIEnterPatrolState(builder);
		return EndIEnterPatrolState(builder);
	}
}
