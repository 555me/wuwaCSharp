using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewLinkNotify)]
public sealed class NewLinkNotify : IMessage<NewLinkNotify>, IMessage, IEquatable<NewLinkNotify>, IDeepCloneable<NewLinkNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LinkIdFieldNumber = 10;

	private int linkId_;

	public const int CurrentFieldNumber = 7;

	private ENewLinkStage current_;

	public const int PlayerIdFieldNumber = 6;

	private int playerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LinkId
	{
		get
		{
			return linkId_;
		}
		set
		{
			linkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENewLinkStage Current
	{
		get
		{
			return current_;
		}
		set
		{
			current_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	public static NewLinkNotify Create()
	{
		return new NewLinkNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkNotify(NewLinkNotify other)
		: this()
	{
		linkId_ = other.linkId_;
		current_ = other.current_;
		playerId_ = other.playerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkNotify Clone()
	{
		return new NewLinkNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewLinkNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewLinkNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LinkId != other.LinkId)
		{
			return false;
		}
		if (Current != other.Current)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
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
		if (LinkId != 0)
		{
			num ^= LinkId.GetHashCode();
		}
		if (Current != ENewLinkStage.NewLinkStageNone)
		{
			num ^= Current.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PlayerId);
		}
		if (Current != ENewLinkStage.NewLinkStageNone)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Current);
		}
		if (LinkId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(LinkId);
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
		if (LinkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinkId);
		}
		if (Current != ENewLinkStage.NewLinkStageNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Current);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewLinkNotify other)
	{
		if (other != null)
		{
			if (other.LinkId != 0)
			{
				LinkId = other.LinkId;
			}
			if (other.Current != ENewLinkStage.NewLinkStageNone)
			{
				Current = other.Current;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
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
			case 48u:
				PlayerId = input.ReadInt32();
				break;
			case 56u:
				Current = (ENewLinkStage)input.ReadEnum();
				break;
			case 80u:
				LinkId = input.ReadInt32();
				break;
			}
		}
	}
}
