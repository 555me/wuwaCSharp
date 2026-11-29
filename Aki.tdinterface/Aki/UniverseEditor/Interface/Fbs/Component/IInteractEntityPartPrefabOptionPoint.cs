using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractEntityPartPrefabOptionPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string UiStyle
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

	public string BindName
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

	public static IInteractEntityPartPrefabOptionPoint GetRootAsIInteractEntityPartPrefabOptionPoint(ByteBuffer _bb)
	{
		return GetRootAsIInteractEntityPartPrefabOptionPoint(_bb, default);
	}

	public static IInteractEntityPartPrefabOptionPoint GetRootAsIInteractEntityPartPrefabOptionPoint(ByteBuffer _bb, IInteractEntityPartPrefabOptionPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractEntityPartPrefabOptionPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUiStyleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetUiStyleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetBindNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBindNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IInteractEntityPartPrefabOptionPoint> CreateIInteractEntityPartPrefabOptionPoint(FlatBufferBuilder builder, StringOffset UiStyleOffset = default(StringOffset), StringOffset BindNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBindName(builder, BindNameOffset);
		AddUiStyle(builder, UiStyleOffset);
		return EndIInteractEntityPartPrefabOptionPoint(builder);
	}

	public static void StartIInteractEntityPartPrefabOptionPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUiStyle(FlatBufferBuilder builder, StringOffset uiStyleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, uiStyleOffset.Value, 0);
	}

	public static void AddBindName(FlatBufferBuilder builder, StringOffset bindNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bindNameOffset.Value, 0);
	}

	public static Offset<IInteractEntityPartPrefabOptionPoint> EndIInteractEntityPartPrefabOptionPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractEntityPartPrefabOptionPoint>(builder.EndTable());
	}

	public IInteractEntityPartPrefabOptionPointT UnPack()
	{
		IInteractEntityPartPrefabOptionPointT interactEntityPartPrefabOptionPointT = new IInteractEntityPartPrefabOptionPointT();
		UnPackTo(interactEntityPartPrefabOptionPointT);
		return interactEntityPartPrefabOptionPointT;
	}

	public void UnPackTo(IInteractEntityPartPrefabOptionPointT _o)
	{
		_o.UiStyle = UiStyle;
		_o.BindName = BindName;
	}

	public static Offset<IInteractEntityPartPrefabOptionPoint> Pack(FlatBufferBuilder builder, IInteractEntityPartPrefabOptionPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset uiStyleOffset = ((_o.UiStyle == null) ? default(StringOffset) : builder.CreateString(_o.UiStyle));
		StringOffset bindNameOffset = ((_o.BindName == null) ? default(StringOffset) : builder.CreateString(_o.BindName));
		return CreateIInteractEntityPartPrefabOptionPoint(builder, uiStyleOffset, bindNameOffset);
	}
}
