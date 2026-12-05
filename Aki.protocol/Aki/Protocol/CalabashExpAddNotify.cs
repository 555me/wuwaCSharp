using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CalabashExpAddNotify)]
public sealed class CalabashExpAddNotify : IMessage<CalabashExpAddNotify>, IMessage, IEquatable<CalabashExpAddNotify>, IDeepCloneable<CalabashExpAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurExpFieldNumber = 14;

	private int curExp_;

	public const int AddExpFieldNumber = 13;

	private int addExp_;

	public const int CurLevelFieldNumber = 6;

	private int curLevel_;

	public const int CalabashCfgFieldNumber = 5;

	private CalabashCfg calabashCfg_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurExp
	{
		get
		{
			return curExp_;
		}
		set
		{
			curExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddExp
	{
		get
		{
			return addExp_;
		}
		set
		{
			addExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLevel
	{
		get
		{
			return curLevel_;
		}
		set
		{
			curLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashCfg CalabashCfg
	{
		get
		{
			return calabashCfg_;
		}
		set
		{
			calabashCfg_ = value;
		}
	}

	public static CalabashExpAddNotify Create()
	{
		return new CalabashExpAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashExpAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashExpAddNotify(CalabashExpAddNotify other)
		: this()
	{
		curExp_ = other.curExp_;
		addExp_ = other.addExp_;
		curLevel_ = other.curLevel_;
		calabashCfg_ = ((other.calabashCfg_ != null) ? other.calabashCfg_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashExpAddNotify Clone()
	{
		return new CalabashExpAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashExpAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashExpAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurExp != other.CurExp)
		{
			return false;
		}
		if (AddExp != other.AddExp)
		{
			return false;
		}
		if (CurLevel != other.CurLevel)
		{
			return false;
		}
		if (!object.Equals(CalabashCfg, other.CalabashCfg))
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
		if (CurExp != 0)
		{
			num ^= CurExp.GetHashCode();
		}
		if (AddExp != 0)
		{
			num ^= AddExp.GetHashCode();
		}
		if (CurLevel != 0)
		{
			num ^= CurLevel.GetHashCode();
		}
		if (calabashCfg_ != null)
		{
			num ^= CalabashCfg.GetHashCode();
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
		if (calabashCfg_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)CalabashCfg);
		}
		if (CurLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurLevel);
		}
		if (AddExp != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AddExp);
		}
		if (CurExp != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CurExp);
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
		if (CurExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurExp);
		}
		if (AddExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddExp);
		}
		if (CurLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLevel);
		}
		if (calabashCfg_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CalabashCfg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalabashExpAddNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CurExp != 0)
		{
			CurExp = other.CurExp;
		}
		if (other.AddExp != 0)
		{
			AddExp = other.AddExp;
		}
		if (other.CurLevel != 0)
		{
			CurLevel = other.CurLevel;
		}
		if (other.calabashCfg_ != null)
		{
			if (calabashCfg_ == null)
			{
				CalabashCfg = new CalabashCfg();
			}
			CalabashCfg.MergeFrom(other.CalabashCfg);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 42u:
				if (calabashCfg_ == null)
				{
					CalabashCfg = new CalabashCfg();
				}
				input.ReadMessage((IMessage)(object)CalabashCfg);
				break;
			case 48u:
				CurLevel = input.ReadInt32();
				break;
			case 104u:
				AddExp = input.ReadInt32();
				break;
			case 112u:
				CurExp = input.ReadInt32();
				break;
			}
		}
	}
}
