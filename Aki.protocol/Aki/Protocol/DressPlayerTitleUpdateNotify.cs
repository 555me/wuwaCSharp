using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DressPlayerTitleUpdateNotify)]
public sealed class DressPlayerTitleUpdateNotify : IMessage<DressPlayerTitleUpdateNotify>, IMessage, IEquatable<DressPlayerTitleUpdateNotify>, IDeepCloneable<DressPlayerTitleUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerTitleIdFieldNumber = 5;

	private int playerTitleId_;

	public const int PlayerTitleExtraParamFieldNumber = 13;

	private int playerTitleExtraParam_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerTitleId
	{
		get
		{
			return playerTitleId_;
		}
		set
		{
			playerTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerTitleExtraParam
	{
		get
		{
			return playerTitleExtraParam_;
		}
		set
		{
			playerTitleExtraParam_ = value;
		}
	}

	public static DressPlayerTitleUpdateNotify Create()
	{
		return new DressPlayerTitleUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DressPlayerTitleUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DressPlayerTitleUpdateNotify(DressPlayerTitleUpdateNotify other)
		: this()
	{
		playerTitleId_ = other.playerTitleId_;
		playerTitleExtraParam_ = other.playerTitleExtraParam_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DressPlayerTitleUpdateNotify Clone()
	{
		return new DressPlayerTitleUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DressPlayerTitleUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DressPlayerTitleUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerTitleId != other.PlayerTitleId)
		{
			return false;
		}
		if (PlayerTitleExtraParam != other.PlayerTitleExtraParam)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerTitleId != 0)
		{
			num ^= PlayerTitleId.GetHashCode();
		}
		if (PlayerTitleExtraParam != 0)
		{
			num ^= PlayerTitleExtraParam.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (PlayerTitleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PlayerTitleExtraParam);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PlayerTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerTitleId);
		}
		if (PlayerTitleExtraParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerTitleExtraParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DressPlayerTitleUpdateNotify other)
	{
		if (other != null)
		{
			if (other.PlayerTitleId != 0)
			{
				PlayerTitleId = other.PlayerTitleId;
			}
			if (other.PlayerTitleExtraParam != 0)
			{
				PlayerTitleExtraParam = other.PlayerTitleExtraParam;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 40u:
				PlayerTitleId = input.ReadInt32();
				break;
			case 104u:
				PlayerTitleExtraParam = input.ReadInt32();
				break;
			}
		}
	}
}
