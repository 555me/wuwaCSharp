using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MonsterGachaDataChangeNotify)]
public sealed class MonsterGachaDataChangeNotify : IMessage<MonsterGachaDataChangeNotify>, IMessage, IEquatable<MonsterGachaDataChangeNotify>, IDeepCloneable<MonsterGachaDataChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonsterGachaDataPbFieldNumber = 13;

	private MonsterGachaDataPb monsterGachaDataPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataPb MonsterGachaDataPb
	{
		get
		{
			return monsterGachaDataPb_;
		}
		set
		{
			monsterGachaDataPb_ = value;
		}
	}

	public static MonsterGachaDataChangeNotify Create()
	{
		return new MonsterGachaDataChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataChangeNotify(MonsterGachaDataChangeNotify other)
		: this()
	{
		monsterGachaDataPb_ = ((other.monsterGachaDataPb_ != null) ? other.monsterGachaDataPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataChangeNotify Clone()
	{
		return new MonsterGachaDataChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterGachaDataChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterGachaDataChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MonsterGachaDataPb, other.MonsterGachaDataPb))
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
		if (monsterGachaDataPb_ != null)
		{
			num ^= MonsterGachaDataPb.GetHashCode();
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
		if (monsterGachaDataPb_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MonsterGachaDataPb);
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
		if (monsterGachaDataPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterGachaDataPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterGachaDataChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.monsterGachaDataPb_ != null)
		{
			if (monsterGachaDataPb_ == null)
			{
				MonsterGachaDataPb = new MonsterGachaDataPb();
			}
			MonsterGachaDataPb.MergeFrom(other.MonsterGachaDataPb);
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
			if (monsterGachaDataPb_ == null)
			{
				MonsterGachaDataPb = new MonsterGachaDataPb();
			}
			input.ReadMessage((IMessage)(object)MonsterGachaDataPb);
		}
	}
}
