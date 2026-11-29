using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEntityDeployConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Folder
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

	public string SubFolder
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

	public static IEntityDeployConfig GetRootAsIEntityDeployConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityDeployConfig(_bb, default);
	}

	public static IEntityDeployConfig GetRootAsIEntityDeployConfig(ByteBuffer _bb, IEntityDeployConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDeployConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFolderBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetFolderArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetSubFolderBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubFolderArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEntityDeployConfig> CreateIEntityDeployConfig(FlatBufferBuilder builder, StringOffset FolderOffset = default(StringOffset), StringOffset SubFolderOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubFolder(builder, SubFolderOffset);
		AddFolder(builder, FolderOffset);
		return EndIEntityDeployConfig(builder);
	}

	public static void StartIEntityDeployConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFolder(FlatBufferBuilder builder, StringOffset folderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, folderOffset.Value, 0);
	}

	public static void AddSubFolder(FlatBufferBuilder builder, StringOffset subFolderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subFolderOffset.Value, 0);
	}

	public static Offset<IEntityDeployConfig> EndIEntityDeployConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDeployConfig>(builder.EndTable());
	}

	public IEntityDeployConfigT UnPack()
	{
		IEntityDeployConfigT entityDeployConfigT = new IEntityDeployConfigT();
		UnPackTo(entityDeployConfigT);
		return entityDeployConfigT;
	}

	public void UnPackTo(IEntityDeployConfigT _o)
	{
		_o.Folder = Folder;
		_o.SubFolder = SubFolder;
	}

	public static Offset<IEntityDeployConfig> Pack(FlatBufferBuilder builder, IEntityDeployConfigT _o)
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
		StringOffset folderOffset = ((_o.Folder == null) ? default(StringOffset) : builder.CreateString(_o.Folder));
		StringOffset subFolderOffset = ((_o.SubFolder == null) ? default(StringOffset) : builder.CreateString(_o.SubFolder));
		return CreateIEntityDeployConfig(builder, folderOffset, subFolderOffset);
	}
}
