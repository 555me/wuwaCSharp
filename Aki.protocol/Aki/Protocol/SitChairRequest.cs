using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SitChairRequest)]
public sealed class SitChairRequest : IMessage<SitChairRequest>, IMessage, IEquatable<SitChairRequest>, IDeepCloneable<SitChairRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 12;

	private long entityId_;

	public const int IsSitDownFieldNumber = 3;

	private bool isSitDown_;

	public const int DataFieldNumber = 7;

	private CombatCommon data_;

	public const int RequestFieldNumber = 15;

	private AnimationStateChangedRequest request_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSitDown
	{
		get
		{
			return isSitDown_;
		}
		set
		{
			isSitDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon Data
	{
		get
		{
			return data_;
		}
		set
		{
			data_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedRequest Request
	{
		get
		{
			return request_;
		}
		set
		{
			request_ = value;
		}
	}

	public static SitChairRequest Create()
	{
		return new SitChairRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SitChairRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SitChairRequest(SitChairRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		isSitDown_ = other.isSitDown_;
		data_ = ((other.data_ != null) ? other.data_.Clone() : null);
		request_ = ((other.request_ != null) ? other.request_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SitChairRequest Clone()
	{
		return new SitChairRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SitChairRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SitChairRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsSitDown != other.IsSitDown)
		{
			return false;
		}
		if (!object.Equals(Data, other.Data))
		{
			return false;
		}
		if (!object.Equals(Request, other.Request))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsSitDown)
		{
			num ^= IsSitDown.GetHashCode();
		}
		if (data_ != null)
		{
			num ^= Data.GetHashCode();
		}
		if (request_ != null)
		{
			num ^= Request.GetHashCode();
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
		if (IsSitDown)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSitDown);
		}
		if (data_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Data);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(EntityId);
		}
		if (request_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Request);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (IsSitDown)
		{
			num += 2;
		}
		if (data_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Data);
		}
		if (request_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Request);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SitChairRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.IsSitDown)
		{
			IsSitDown = other.IsSitDown;
		}
		if (other.data_ != null)
		{
			if (data_ == null)
			{
				Data = new CombatCommon();
			}
			Data.MergeFrom(other.Data);
		}
		if (other.request_ != null)
		{
			if (request_ == null)
			{
				Request = new AnimationStateChangedRequest();
			}
			Request.MergeFrom(other.Request);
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
			case 24u:
				IsSitDown = input.ReadBool();
				break;
			case 58u:
				if (data_ == null)
				{
					Data = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)Data);
				break;
			case 96u:
				EntityId = input.ReadInt64();
				break;
			case 122u:
				if (request_ == null)
				{
					Request = new AnimationStateChangedRequest();
				}
				input.ReadMessage((IMessage)(object)Request);
				break;
			}
		}
	}
}
