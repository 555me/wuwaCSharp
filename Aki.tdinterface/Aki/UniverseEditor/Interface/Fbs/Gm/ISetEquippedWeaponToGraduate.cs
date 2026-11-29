using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISetEquippedWeaponToGraduate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetEquippedWeaponToGraduate GetRootAsISetEquippedWeaponToGraduate(ByteBuffer _bb)
	{
		return GetRootAsISetEquippedWeaponToGraduate(_bb, default);
	}

	public static ISetEquippedWeaponToGraduate GetRootAsISetEquippedWeaponToGraduate(ByteBuffer _bb, ISetEquippedWeaponToGraduate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetEquippedWeaponToGraduate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetEquippedWeaponToGraduate> CreateISetEquippedWeaponToGraduate(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetEquippedWeaponToGraduate(builder);
	}

	public static void StartISetEquippedWeaponToGraduate(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetEquippedWeaponToGraduate> EndISetEquippedWeaponToGraduate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetEquippedWeaponToGraduate>(builder.EndTable());
	}

	public ISetEquippedWeaponToGraduateT UnPack()
	{
		ISetEquippedWeaponToGraduateT setEquippedWeaponToGraduateT = new ISetEquippedWeaponToGraduateT();
		UnPackTo(setEquippedWeaponToGraduateT);
		return setEquippedWeaponToGraduateT;
	}

	public void UnPackTo(ISetEquippedWeaponToGraduateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetEquippedWeaponToGraduate> Pack(FlatBufferBuilder builder, ISetEquippedWeaponToGraduateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetEquippedWeaponToGraduate(builder, _o.Type);
	}
}
