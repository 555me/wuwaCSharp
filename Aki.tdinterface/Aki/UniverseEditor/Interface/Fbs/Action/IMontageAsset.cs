using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageAsset : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMontageConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMontageConfigType.Asset;
			}
			return (EMontageConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Asset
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

	public static IMontageAsset GetRootAsIMontageAsset(ByteBuffer _bb)
	{
		return GetRootAsIMontageAsset(_bb, default);
	}

	public static IMontageAsset GetRootAsIMontageAsset(ByteBuffer _bb, IMontageAsset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageAsset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAssetBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAssetArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMontageAsset> CreateIMontageAsset(FlatBufferBuilder builder, EMontageConfigType Type = EMontageConfigType.Asset, StringOffset AssetOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAsset(builder, AssetOffset);
		AddType(builder, Type);
		return EndIMontageAsset(builder);
	}

	public static void StartIMontageAsset(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMontageConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAsset(FlatBufferBuilder builder, StringOffset assetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, assetOffset.Value, 0);
	}

	public static Offset<IMontageAsset> EndIMontageAsset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageAsset>(builder.EndTable());
	}

	public IMontageAssetT UnPack()
	{
		IMontageAssetT montageAssetT = new IMontageAssetT();
		UnPackTo(montageAssetT);
		return montageAssetT;
	}

	public void UnPackTo(IMontageAssetT _o)
	{
		_o.Type = Type;
		_o.Asset = Asset;
	}

	public static Offset<IMontageAsset> Pack(FlatBufferBuilder builder, IMontageAssetT _o)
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
		StringOffset assetOffset = ((_o.Asset == null) ? default(StringOffset) : builder.CreateString(_o.Asset));
		return CreateIMontageAsset(builder, _o.Type, assetOffset);
	}
}
