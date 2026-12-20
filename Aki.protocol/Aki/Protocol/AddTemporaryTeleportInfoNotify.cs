using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddTemporaryTeleportInfoNotify)]
public sealed class AddTemporaryTeleportInfoNotify : IMessage<AddTemporaryTeleportInfoNotify>, IMessage, IEquatable<AddTemporaryTeleportInfoNotify>, IDeepCloneable<AddTemporaryTeleportInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TemporaryTeleportInfoFieldNumber = 3;

	private TemporaryTeleportInfo temporaryTeleportInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportInfo TemporaryTeleportInfo
	{
		get
		{
			return temporaryTeleportInfo_;
		}
		set
		{
			temporaryTeleportInfo_ = value;
		}
	}

	public static AddTemporaryTeleportInfoNotify Create()
	{
		return new AddTemporaryTeleportInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTemporaryTeleportInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTemporaryTeleportInfoNotify(AddTemporaryTeleportInfoNotify other)
		: this()
	{
		temporaryTeleportInfo_ = ((other.temporaryTeleportInfo_ != null) ? other.temporaryTeleportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTemporaryTeleportInfoNotify Clone()
	{
		return new AddTemporaryTeleportInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddTemporaryTeleportInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddTemporaryTeleportInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TemporaryTeleportInfo, other.TemporaryTeleportInfo))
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
		if (temporaryTeleportInfo_ != null)
		{
			num ^= TemporaryTeleportInfo.GetHashCode();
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
		if (temporaryTeleportInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TemporaryTeleportInfo);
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
		if (temporaryTeleportInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TemporaryTeleportInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddTemporaryTeleportInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.temporaryTeleportInfo_ != null)
		{
			if (temporaryTeleportInfo_ == null)
			{
				TemporaryTeleportInfo = new TemporaryTeleportInfo();
			}
			TemporaryTeleportInfo.MergeFrom(other.TemporaryTeleportInfo);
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
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (temporaryTeleportInfo_ == null)
			{
				TemporaryTeleportInfo = new TemporaryTeleportInfo();
			}
			input.ReadMessage((IMessage)(object)TemporaryTeleportInfo);
		}
	}
}
