using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public struct IAcmFree : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAngularConstraintMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAngularConstraintMotion.ACM_Free;
			}
			return (EAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAcmFree GetRootAsIAcmFree(ByteBuffer _bb)
	{
		return GetRootAsIAcmFree(_bb, default);
	}

	public static IAcmFree GetRootAsIAcmFree(ByteBuffer _bb, IAcmFree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAcmFree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAcmFree> CreateIAcmFree(FlatBufferBuilder builder, EAngularConstraintMotion Type = EAngularConstraintMotion.ACM_Free)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAcmFree(builder);
	}

	public static void StartIAcmFree(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAngularConstraintMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAcmFree> EndIAcmFree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAcmFree>(builder.EndTable());
	}

	public IAcmFreeT UnPack()
	{
		IAcmFreeT acmFreeT = new IAcmFreeT();
		UnPackTo(acmFreeT);
		return acmFreeT;
	}

	public void UnPackTo(IAcmFreeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAcmFree> Pack(FlatBufferBuilder builder, IAcmFreeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAcmFree(builder, _o.Type);
	}
}
