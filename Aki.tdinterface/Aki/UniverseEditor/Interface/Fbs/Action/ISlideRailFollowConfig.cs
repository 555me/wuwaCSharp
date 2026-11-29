using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailFollowConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FollowDaPath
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

	public static ISlideRailFollowConfig GetRootAsISlideRailFollowConfig(ByteBuffer _bb)
	{
		return GetRootAsISlideRailFollowConfig(_bb, default);
	}

	public static ISlideRailFollowConfig GetRootAsISlideRailFollowConfig(ByteBuffer _bb, ISlideRailFollowConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailFollowConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFollowDaPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetFollowDaPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISlideRailFollowConfig> CreateISlideRailFollowConfig(FlatBufferBuilder builder, int EntityId = 0, StringOffset FollowDaPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFollowDaPath(builder, FollowDaPathOffset);
		AddEntityId(builder, EntityId);
		return EndISlideRailFollowConfig(builder);
	}

	public static void StartISlideRailFollowConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddFollowDaPath(FlatBufferBuilder builder, StringOffset followDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, followDaPathOffset.Value, 0);
	}

	public static Offset<ISlideRailFollowConfig> EndISlideRailFollowConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideRailFollowConfig>(builder.EndTable());
	}

	public ISlideRailFollowConfigT UnPack()
	{
		ISlideRailFollowConfigT slideRailFollowConfigT = new ISlideRailFollowConfigT();
		UnPackTo(slideRailFollowConfigT);
		return slideRailFollowConfigT;
	}

	public void UnPackTo(ISlideRailFollowConfigT _o)
	{
		_o.EntityId = EntityId;
		_o.FollowDaPath = FollowDaPath;
	}

	public static Offset<ISlideRailFollowConfig> Pack(FlatBufferBuilder builder, ISlideRailFollowConfigT _o)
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
		StringOffset followDaPathOffset = ((_o.FollowDaPath == null) ? default(StringOffset) : builder.CreateString(_o.FollowDaPath));
		return CreateISlideRailFollowConfig(builder, _o.EntityId, followDaPathOffset);
	}
}
