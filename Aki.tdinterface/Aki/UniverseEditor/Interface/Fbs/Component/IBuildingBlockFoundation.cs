using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuildingBlockFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundation.CategoryMatching;
			}
			return (EItemFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuildingBlockFoundation GetRootAsIBuildingBlockFoundation(ByteBuffer _bb)
	{
		return GetRootAsIBuildingBlockFoundation(_bb, default);
	}

	public static IBuildingBlockFoundation GetRootAsIBuildingBlockFoundation(ByteBuffer _bb, IBuildingBlockFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuildingBlockFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBuildingBlockFoundation> CreateIBuildingBlockFoundation(FlatBufferBuilder builder, EItemFoundation Type = EItemFoundation.CategoryMatching)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBuildingBlockFoundation(builder);
	}

	public static void StartIBuildingBlockFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EItemFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBuildingBlockFoundation> EndIBuildingBlockFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuildingBlockFoundation>(builder.EndTable());
	}

	public IBuildingBlockFoundationT UnPack()
	{
		IBuildingBlockFoundationT buildingBlockFoundationT = new IBuildingBlockFoundationT();
		UnPackTo(buildingBlockFoundationT);
		return buildingBlockFoundationT;
	}

	public void UnPackTo(IBuildingBlockFoundationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBuildingBlockFoundation> Pack(FlatBufferBuilder builder, IBuildingBlockFoundationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBuildingBlockFoundation(builder, _o.Type);
	}
}
