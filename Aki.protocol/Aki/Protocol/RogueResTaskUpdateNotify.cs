using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResTaskUpdateNotify)]
public sealed class RogueResTaskUpdateNotify : IMessage<RogueResTaskUpdateNotify>, IMessage, IEquatable<RogueResTaskUpdateNotify>, IDeepCloneable<RogueResTaskUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResBranchTaskThemeFieldNumber = 13;

	private RogueResBranchTaskTheme rogueResBranchTaskTheme_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResBranchTaskTheme RogueResBranchTaskTheme
	{
		get
		{
			return rogueResBranchTaskTheme_;
		}
		set
		{
			rogueResBranchTaskTheme_ = value;
		}
	}

	public static RogueResTaskUpdateNotify Create()
	{
		return new RogueResTaskUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTaskUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTaskUpdateNotify(RogueResTaskUpdateNotify other)
		: this()
	{
		rogueResBranchTaskTheme_ = ((other.rogueResBranchTaskTheme_ != null) ? other.rogueResBranchTaskTheme_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTaskUpdateNotify Clone()
	{
		return new RogueResTaskUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResTaskUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResTaskUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueResBranchTaskTheme, other.RogueResBranchTaskTheme))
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
		if (rogueResBranchTaskTheme_ != null)
		{
			num ^= RogueResBranchTaskTheme.GetHashCode();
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
		if (rogueResBranchTaskTheme_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)RogueResBranchTaskTheme);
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
		if (rogueResBranchTaskTheme_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResBranchTaskTheme);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResTaskUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueResBranchTaskTheme_ != null)
		{
			if (rogueResBranchTaskTheme_ == null)
			{
				RogueResBranchTaskTheme = new RogueResBranchTaskTheme();
			}
			RogueResBranchTaskTheme.MergeFrom(other.RogueResBranchTaskTheme);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (rogueResBranchTaskTheme_ == null)
			{
				RogueResBranchTaskTheme = new RogueResBranchTaskTheme();
			}
			input.ReadMessage((IMessage)(object)RogueResBranchTaskTheme);
		}
	}
}
