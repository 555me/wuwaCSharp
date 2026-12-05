using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GiantResponsePb : IMessage<GiantResponsePb>, IMessage, IEquatable<GiantResponsePb>, IDeepCloneable<GiantResponsePb>, IBufferMessage
{
	public enum GiantResponseOneofCase
	{
		None = 0,
		GiantResponsePlayAnimation = 2,
		GiantResponsePlayFlow = 3
	}

	private static readonly MessageParser<GiantResponsePb> _parser = new MessageParser<GiantResponsePb>((Func<GiantResponsePb>)(() => new GiantResponsePb()));

	private UnknownFieldSet _unknownFields;

	public const int GiantResponseTypeFieldNumber = 1;

	private GiantResponseType giantResponseType_;

	public const int GiantResponsePlayAnimationFieldNumber = 2;

	public const int GiantResponsePlayFlowFieldNumber = 3;

	private object giantResponse_;

	private GiantResponseOneofCase giantResponseCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GiantResponsePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponseType GiantResponseType
	{
		get
		{
			return giantResponseType_;
		}
		set
		{
			giantResponseType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePlayAnimationPb GiantResponsePlayAnimation
	{
		get
		{
			if (giantResponseCase_ != GiantResponseOneofCase.GiantResponsePlayAnimation)
			{
				return null;
			}
			return (GiantResponsePlayAnimationPb)giantResponse_;
		}
		set
		{
			giantResponse_ = value;
			giantResponseCase_ = ((value != null) ? GiantResponseOneofCase.GiantResponsePlayAnimation : GiantResponseOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePlayFlowPb GiantResponsePlayFlow
	{
		get
		{
			if (giantResponseCase_ != GiantResponseOneofCase.GiantResponsePlayFlow)
			{
				return null;
			}
			return (GiantResponsePlayFlowPb)giantResponse_;
		}
		set
		{
			giantResponse_ = value;
			giantResponseCase_ = ((value != null) ? GiantResponseOneofCase.GiantResponsePlayFlow : GiantResponseOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponseOneofCase GiantResponseCase => giantResponseCase_;

	public static GiantResponsePb Create()
	{
		return new GiantResponsePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePb(GiantResponsePb other)
		: this()
	{
		giantResponseType_ = other.giantResponseType_;
		switch (other.GiantResponseCase)
		{
		case GiantResponseOneofCase.GiantResponsePlayAnimation:
			GiantResponsePlayAnimation = other.GiantResponsePlayAnimation.Clone();
			break;
		case GiantResponseOneofCase.GiantResponsePlayFlow:
			GiantResponsePlayFlow = other.GiantResponsePlayFlow.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePb Clone()
	{
		return new GiantResponsePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGiantResponse()
	{
		giantResponseCase_ = GiantResponseOneofCase.None;
		giantResponse_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantResponsePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantResponsePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GiantResponseType != other.GiantResponseType)
		{
			return false;
		}
		if (!object.Equals(GiantResponsePlayAnimation, other.GiantResponsePlayAnimation))
		{
			return false;
		}
		if (!object.Equals(GiantResponsePlayFlow, other.GiantResponsePlayFlow))
		{
			return false;
		}
		if (GiantResponseCase != other.GiantResponseCase)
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
		if (GiantResponseType != GiantResponseType.PlayAnimation)
		{
			num ^= GiantResponseType.GetHashCode();
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayAnimation)
		{
			num ^= GiantResponsePlayAnimation.GetHashCode();
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayFlow)
		{
			num ^= GiantResponsePlayFlow.GetHashCode();
		}
		num ^= (int)giantResponseCase_;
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
		if (GiantResponseType != GiantResponseType.PlayAnimation)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)GiantResponseType);
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayAnimation)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GiantResponsePlayAnimation);
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayFlow)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)GiantResponsePlayFlow);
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
		if (GiantResponseType != GiantResponseType.PlayAnimation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiantResponseType);
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayAnimation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantResponsePlayAnimation);
		}
		if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayFlow)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantResponsePlayFlow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantResponsePb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.GiantResponseType != GiantResponseType.PlayAnimation)
		{
			GiantResponseType = other.GiantResponseType;
		}
		switch (other.GiantResponseCase)
		{
		case GiantResponseOneofCase.GiantResponsePlayAnimation:
			if (GiantResponsePlayAnimation == null)
			{
				GiantResponsePlayAnimation = new GiantResponsePlayAnimationPb();
			}
			GiantResponsePlayAnimation.MergeFrom(other.GiantResponsePlayAnimation);
			break;
		case GiantResponseOneofCase.GiantResponsePlayFlow:
			if (GiantResponsePlayFlow == null)
			{
				GiantResponsePlayFlow = new GiantResponsePlayFlowPb();
			}
			GiantResponsePlayFlow.MergeFrom(other.GiantResponsePlayFlow);
			break;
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
				GiantResponseType = (GiantResponseType)input.ReadEnum();
				break;
			case 18u:
			{
				GiantResponsePlayAnimationPb giantResponsePlayAnimationPb = new GiantResponsePlayAnimationPb();
				if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayAnimation)
				{
					giantResponsePlayAnimationPb.MergeFrom(GiantResponsePlayAnimation);
				}
				input.ReadMessage((IMessage)(object)giantResponsePlayAnimationPb);
				GiantResponsePlayAnimation = giantResponsePlayAnimationPb;
				break;
			}
			case 26u:
			{
				GiantResponsePlayFlowPb giantResponsePlayFlowPb = new GiantResponsePlayFlowPb();
				if (giantResponseCase_ == GiantResponseOneofCase.GiantResponsePlayFlow)
				{
					giantResponsePlayFlowPb.MergeFrom(GiantResponsePlayFlow);
				}
				input.ReadMessage((IMessage)(object)giantResponsePlayFlowPb);
				GiantResponsePlayFlow = giantResponsePlayFlowPb;
				break;
			}
			}
		}
	}
}
