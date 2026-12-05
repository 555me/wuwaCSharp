using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISignalDevice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConfigLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISignalDevice GetRootAsISignalDevice(ByteBuffer _bb)
	{
		return GetRootAsISignalDevice(_bb, default);
	}

	public static ISignalDevice GetRootAsISignalDevice(ByteBuffer _bb, ISignalDevice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISignalDevice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IColorPiece? Config(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IColorPiece).__assign(__p.__vector(num) + j, __p.bb);
	}

	public static Offset<ISignalDevice> CreateISignalDevice(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, VectorOffset ConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddType(builder, Type);
		return EndISignalDevice(builder);
	}

	public static void StartISignalDevice(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<ISignalDevice> EndISignalDevice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISignalDevice>(builder.EndTable());
	}

	public ISignalDeviceT UnPack()
	{
		ISignalDeviceT signalDeviceT = new ISignalDeviceT();
		UnPackTo(signalDeviceT);
		return signalDeviceT;
	}

	public void UnPackTo(ISignalDeviceT _o)
	{
		_o.Type = Type;
		_o.Config = new List<IColorPieceT>();
		for (int i = 0; i < ConfigLength; i++)
		{
			_o.Config.Add(Config(i).HasValue ? Config(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISignalDevice> Pack(FlatBufferBuilder builder, ISignalDeviceT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			StartConfigVector(builder, _o.Config.Count);
			for (int num = _o.Config.Count - 1; num >= 0; num--)
			{
				IColorPiece.Pack(builder, _o.Config[num]);
			}
			configOffset = builder.EndVector();
		}
		return CreateISignalDevice(builder, _o.Type, configOffset);
	}
}
