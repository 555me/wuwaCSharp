using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IUpdateSceneRoles : IFlatbufferObject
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

	public string Group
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

	public static IUpdateSceneRoles GetRootAsIUpdateSceneRoles(ByteBuffer _bb)
	{
		return GetRootAsIUpdateSceneRoles(_bb, default);
	}

	public static IUpdateSceneRoles GetRootAsIUpdateSceneRoles(ByteBuffer _bb, IUpdateSceneRoles obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUpdateSceneRoles __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGroupArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IUpdateSceneRoles> CreateIUpdateSceneRoles(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, StringOffset GroupOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGroup(builder, GroupOffset);
		AddType(builder, Type);
		return EndIUpdateSceneRoles(builder);
	}

	public static void StartIUpdateSceneRoles(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGroup(FlatBufferBuilder builder, StringOffset groupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupOffset.Value, 0);
	}

	public static Offset<IUpdateSceneRoles> EndIUpdateSceneRoles(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUpdateSceneRoles>(builder.EndTable());
	}

	public IUpdateSceneRolesT UnPack()
	{
		IUpdateSceneRolesT updateSceneRolesT = new IUpdateSceneRolesT();
		UnPackTo(updateSceneRolesT);
		return updateSceneRolesT;
	}

	public void UnPackTo(IUpdateSceneRolesT _o)
	{
		_o.Type = Type;
		_o.Group = Group;
	}

	public static Offset<IUpdateSceneRoles> Pack(FlatBufferBuilder builder, IUpdateSceneRolesT _o)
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
		StringOffset groupOffset = ((_o.Group == null) ? default(StringOffset) : builder.CreateString(_o.Group));
		return CreateIUpdateSceneRoles(builder, _o.Type, groupOffset);
	}
}
