using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlSaveMatchBriefNotify)]
public sealed class DangoBrawlSaveMatchBriefNotify : IMessage<DangoBrawlSaveMatchBriefNotify>, IMessage, IEquatable<DangoBrawlSaveMatchBriefNotify>, IDeepCloneable<DangoBrawlSaveMatchBriefNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SaveMatchBriefFieldNumber = 1;

	private DangoBrawlSaveMatchBrief saveMatchBrief_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSaveMatchBrief SaveMatchBrief
	{
		get
		{
			return saveMatchBrief_;
		}
		set
		{
			saveMatchBrief_ = value;
		}
	}

	public static DangoBrawlSaveMatchBriefNotify Create()
	{
		return new DangoBrawlSaveMatchBriefNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSaveMatchBriefNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSaveMatchBriefNotify(DangoBrawlSaveMatchBriefNotify other)
		: this()
	{
		saveMatchBrief_ = ((other.saveMatchBrief_ != null) ? other.saveMatchBrief_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSaveMatchBriefNotify Clone()
	{
		return new DangoBrawlSaveMatchBriefNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlSaveMatchBriefNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlSaveMatchBriefNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SaveMatchBrief, other.SaveMatchBrief))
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
		if (saveMatchBrief_ != null)
		{
			num ^= SaveMatchBrief.GetHashCode();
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
		if (saveMatchBrief_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SaveMatchBrief);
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
		if (saveMatchBrief_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SaveMatchBrief);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlSaveMatchBriefNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.saveMatchBrief_ != null)
		{
			if (saveMatchBrief_ == null)
			{
				SaveMatchBrief = new DangoBrawlSaveMatchBrief();
			}
			SaveMatchBrief.MergeFrom(other.SaveMatchBrief);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (saveMatchBrief_ == null)
			{
				SaveMatchBrief = new DangoBrawlSaveMatchBrief();
			}
			input.ReadMessage((IMessage)(object)SaveMatchBrief);
		}
	}
}
