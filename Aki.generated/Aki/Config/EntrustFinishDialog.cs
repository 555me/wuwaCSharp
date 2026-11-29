using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EntrustFinishDialog : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int EntrustId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Level
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UpDialog
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnchangedDialog
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UpDialogGirl
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnchangedDialogGirl
	{
		get
		{
			int num = __p.__offset(16);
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

	public static EntrustFinishDialog GetRootAsEntrustFinishDialog(ByteBuffer _bb)
	{
		return GetRootAsEntrustFinishDialog(_bb, default);
	}

	public static EntrustFinishDialog GetRootAsEntrustFinishDialog(ByteBuffer _bb, EntrustFinishDialog obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EntrustFinishDialog __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUpDialogBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetUpDialogArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnchangedDialogBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetUnchangedDialogArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUpDialogGirlBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetUpDialogGirlArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnchangedDialogGirlBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetUnchangedDialogGirlArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}
}
