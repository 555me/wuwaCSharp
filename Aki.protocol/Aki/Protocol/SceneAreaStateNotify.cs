using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneAreaStateNotify)]
public sealed class SceneAreaStateNotify : IMessage<SceneAreaStateNotify>, IMessage, IEquatable<SceneAreaStateNotify>, IDeepCloneable<SceneAreaStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AreaStateFieldNumber = 15;

	private SceneAreaState areaState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneAreaState AreaState
	{
		get
		{
			return areaState_;
		}
		set
		{
			areaState_ = value;
		}
	}

	public static SceneAreaStateNotify Create()
	{
		return new SceneAreaStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneAreaStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneAreaStateNotify(SceneAreaStateNotify other)
		: this()
	{
		areaState_ = ((other.areaState_ != null) ? other.areaState_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneAreaStateNotify Clone()
	{
		return new SceneAreaStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneAreaStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneAreaStateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AreaState, other.AreaState))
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
		if (areaState_ != null)
		{
			num ^= AreaState.GetHashCode();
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
		if (areaState_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)AreaState);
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
		if (areaState_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AreaState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneAreaStateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.areaState_ != null)
		{
			if (areaState_ == null)
			{
				AreaState = new SceneAreaState();
			}
			AreaState.MergeFrom(other.AreaState);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (areaState_ == null)
			{
				AreaState = new SceneAreaState();
			}
			input.ReadMessage((IMessage)(object)AreaState);
		}
	}
}
