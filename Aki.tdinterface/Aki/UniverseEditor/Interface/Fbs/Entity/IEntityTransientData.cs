using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityTransientData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityTransientData GetRootAsIEntityTransientData(ByteBuffer _bb)
	{
		return GetRootAsIEntityTransientData(_bb, default);
	}

	public static IEntityTransientData GetRootAsIEntityTransientData(ByteBuffer _bb, IEntityTransientData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTransientData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIEntityTransientData(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IEntityTransientData> EndIEntityTransientData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTransientData>(builder.EndTable());
	}

	public IEntityTransientDataT UnPack()
	{
		IEntityTransientDataT entityTransientDataT = new IEntityTransientDataT();
		UnPackTo(entityTransientDataT);
		return entityTransientDataT;
	}

	public void UnPackTo(IEntityTransientDataT _o)
	{
	}

	public static Offset<IEntityTransientData> Pack(FlatBufferBuilder builder, IEntityTransientDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIEntityTransientData(builder);
		return EndIEntityTransientData(builder);
	}
}
