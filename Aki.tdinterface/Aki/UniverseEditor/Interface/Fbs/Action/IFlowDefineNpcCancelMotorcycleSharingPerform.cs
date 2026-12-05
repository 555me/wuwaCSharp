using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowDefineNpcCancelMotorcycleSharingPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Key
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IFlowDefineNpcCancelMotorcycleSharingPerform GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(ByteBuffer _bb)
	{
		return GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(_bb, default);
	}

	public static IFlowDefineNpcCancelMotorcycleSharingPerform GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(ByteBuffer _bb, IFlowDefineNpcCancelMotorcycleSharingPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFlowDefineNpcCancelMotorcycleSharingPerform> CreateIFlowDefineNpcCancelMotorcycleSharingPerform(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand, StringOffset KeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddKey(builder, KeyOffset);
		AddType(builder, Type);
		return EndIFlowDefineNpcCancelMotorcycleSharingPerform(builder);
	}

	public static void StartIFlowDefineNpcCancelMotorcycleSharingPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, keyOffset.Value, 0);
	}

	public static Offset<IFlowDefineNpcCancelMotorcycleSharingPerform> EndIFlowDefineNpcCancelMotorcycleSharingPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowDefineNpcCancelMotorcycleSharingPerform>(builder.EndTable());
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerformT UnPack()
	{
		IFlowDefineNpcCancelMotorcycleSharingPerformT flowDefineNpcCancelMotorcycleSharingPerformT = new IFlowDefineNpcCancelMotorcycleSharingPerformT();
		UnPackTo(flowDefineNpcCancelMotorcycleSharingPerformT);
		return flowDefineNpcCancelMotorcycleSharingPerformT;
	}

	public void UnPackTo(IFlowDefineNpcCancelMotorcycleSharingPerformT _o)
	{
		_o.Type = Type;
		_o.Key = Key;
	}

	public static Offset<IFlowDefineNpcCancelMotorcycleSharingPerform> Pack(FlatBufferBuilder builder, IFlowDefineNpcCancelMotorcycleSharingPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		return CreateIFlowDefineNpcCancelMotorcycleSharingPerform(builder, _o.Type, keyOffset);
	}
}
