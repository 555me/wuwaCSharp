using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMarkMainStateTextTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTargetName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMarkMainStateTextTarget GetRootAsIMarkMainStateTextTarget(ByteBuffer _bb)
	{
		return GetRootAsIMarkMainStateTextTarget(_bb, default);
	}

	public static IMarkMainStateTextTarget GetRootAsIMarkMainStateTextTarget(ByteBuffer _bb, IMarkMainStateTextTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMarkMainStateTextTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTargetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTargetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IMarkMainStateTextTarget> CreateIMarkMainStateTextTarget(FlatBufferBuilder builder, StringOffset TidTargetNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTidTargetName(builder, TidTargetNameOffset);
		return EndIMarkMainStateTextTarget(builder);
	}

	public static void StartIMarkMainStateTextTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTidTargetName(FlatBufferBuilder builder, StringOffset tidTargetNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTargetNameOffset.Value, 0);
	}

	public static Offset<IMarkMainStateTextTarget> EndIMarkMainStateTextTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMarkMainStateTextTarget>(builder.EndTable());
	}

	public IMarkMainStateTextTargetT UnPack()
	{
		IMarkMainStateTextTargetT markMainStateTextTargetT = new IMarkMainStateTextTargetT();
		UnPackTo(markMainStateTextTargetT);
		return markMainStateTextTargetT;
	}

	public void UnPackTo(IMarkMainStateTextTargetT _o)
	{
		_o.TidTargetName = TidTargetName;
	}

	public static Offset<IMarkMainStateTextTarget> Pack(FlatBufferBuilder builder, IMarkMainStateTextTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTargetNameOffset = ((_o.TidTargetName == null) ? default(StringOffset) : builder.CreateString(_o.TidTargetName));
		return CreateIMarkMainStateTextTarget(builder, tidTargetNameOffset);
	}
}
