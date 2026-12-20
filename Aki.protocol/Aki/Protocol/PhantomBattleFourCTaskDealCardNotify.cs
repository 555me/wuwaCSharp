using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleFourCTaskDealCardNotify)]
public sealed class PhantomBattleFourCTaskDealCardNotify : IMessage<PhantomBattleFourCTaskDealCardNotify>, IMessage, IEquatable<PhantomBattleFourCTaskDealCardNotify>, IDeepCloneable<PhantomBattleFourCTaskDealCardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfoFieldNumber = 11;

	private PhantomBattleHandCardInfo phantomBattleHandCardInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfo PhantomBattleHandCardInfo
	{
		get
		{
			return phantomBattleHandCardInfo_;
		}
		set
		{
			phantomBattleHandCardInfo_ = value;
		}
	}

	public static PhantomBattleFourCTaskDealCardNotify Create()
	{
		return new PhantomBattleFourCTaskDealCardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourCTaskDealCardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourCTaskDealCardNotify(PhantomBattleFourCTaskDealCardNotify other)
		: this()
	{
		phantomBattleHandCardInfo_ = ((other.phantomBattleHandCardInfo_ != null) ? other.phantomBattleHandCardInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourCTaskDealCardNotify Clone()
	{
		return new PhantomBattleFourCTaskDealCardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleFourCTaskDealCardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleFourCTaskDealCardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleHandCardInfo, other.PhantomBattleHandCardInfo))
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
		if (phantomBattleHandCardInfo_ != null)
		{
			num ^= PhantomBattleHandCardInfo.GetHashCode();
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
		if (phantomBattleHandCardInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)PhantomBattleHandCardInfo);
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
		if (phantomBattleHandCardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleHandCardInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleFourCTaskDealCardNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleHandCardInfo_ != null)
		{
			if (phantomBattleHandCardInfo_ == null)
			{
				PhantomBattleHandCardInfo = new PhantomBattleHandCardInfo();
			}
			PhantomBattleHandCardInfo.MergeFrom(other.PhantomBattleHandCardInfo);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (phantomBattleHandCardInfo_ == null)
			{
				PhantomBattleHandCardInfo = new PhantomBattleHandCardInfo();
			}
			input.ReadMessage((IMessage)(object)PhantomBattleHandCardInfo);
		}
	}
}
