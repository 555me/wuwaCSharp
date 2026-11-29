using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixFoundationRelation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixFoundationRelation GetRootAsIFixFoundationRelation(ByteBuffer _bb)
	{
		return GetRootAsIFixFoundationRelation(_bb, default);
	}

	public static IFixFoundationRelation GetRootAsIFixFoundationRelation(ByteBuffer _bb, IFixFoundationRelation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixFoundationRelation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIFixFoundationRelation(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IFixFoundationRelation> EndIFixFoundationRelation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixFoundationRelation>(builder.EndTable());
	}

	public IFixFoundationRelationT UnPack()
	{
		IFixFoundationRelationT fixFoundationRelationT = new IFixFoundationRelationT();
		UnPackTo(fixFoundationRelationT);
		return fixFoundationRelationT;
	}

	public void UnPackTo(IFixFoundationRelationT _o)
	{
	}

	public static Offset<IFixFoundationRelation> Pack(FlatBufferBuilder builder, IFixFoundationRelationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIFixFoundationRelation(builder);
		return EndIFixFoundationRelation(builder);
	}
}
