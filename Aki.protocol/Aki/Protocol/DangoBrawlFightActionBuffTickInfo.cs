using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionBuffTickInfo : IMessage<DangoBrawlFightActionBuffTickInfo>, IMessage, IEquatable<DangoBrawlFightActionBuffTickInfo>, IDeepCloneable<DangoBrawlFightActionBuffTickInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffUIdFieldNumber = 1;

	private int buffUId_;

	public const int DamageInfoFieldNumber = 2;

	private DangoBrawlDamageInfo damageInfo_;

	public const int NextReadyMsFieldNumber = 3;

	private int nextReadyMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffUId
	{
		get
		{
			return buffUId_;
		}
		set
		{
			buffUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageInfo DamageInfo
	{
		get
		{
			return damageInfo_;
		}
		set
		{
			damageInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextReadyMs
	{
		get
		{
			return nextReadyMs_;
		}
		set
		{
			nextReadyMs_ = value;
		}
	}

	public static DangoBrawlFightActionBuffTickInfo Create()
	{
		return new DangoBrawlFightActionBuffTickInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffTickInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffTickInfo(DangoBrawlFightActionBuffTickInfo other)
		: this()
	{
		buffUId_ = other.buffUId_;
		damageInfo_ = ((other.damageInfo_ != null) ? other.damageInfo_.Clone() : null);
		nextReadyMs_ = other.nextReadyMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffTickInfo Clone()
	{
		return new DangoBrawlFightActionBuffTickInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionBuffTickInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionBuffTickInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffUId != other.BuffUId)
		{
			return false;
		}
		if (!object.Equals(DamageInfo, other.DamageInfo))
		{
			return false;
		}
		if (NextReadyMs != other.NextReadyMs)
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
		if (BuffUId != 0)
		{
			num ^= BuffUId.GetHashCode();
		}
		if (damageInfo_ != null)
		{
			num ^= DamageInfo.GetHashCode();
		}
		if (NextReadyMs != 0)
		{
			num ^= NextReadyMs.GetHashCode();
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
		if (BuffUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffUId);
		}
		if (damageInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)DamageInfo);
		}
		if (NextReadyMs != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(NextReadyMs);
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
		if (BuffUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffUId);
		}
		if (damageInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageInfo);
		}
		if (NextReadyMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextReadyMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionBuffTickInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.BuffUId != 0)
		{
			BuffUId = other.BuffUId;
		}
		if (other.damageInfo_ != null)
		{
			if (damageInfo_ == null)
			{
				DamageInfo = new DangoBrawlDamageInfo();
			}
			DamageInfo.MergeFrom(other.DamageInfo);
		}
		if (other.NextReadyMs != 0)
		{
			NextReadyMs = other.NextReadyMs;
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
			case 8u:
				BuffUId = input.ReadInt32();
				break;
			case 18u:
				if (damageInfo_ == null)
				{
					DamageInfo = new DangoBrawlDamageInfo();
				}
				input.ReadMessage((IMessage)(object)DamageInfo);
				break;
			case 24u:
				NextReadyMs = input.ReadInt32();
				break;
			}
		}
	}
}
