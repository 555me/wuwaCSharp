using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.JoinSceneNotifyConfirmRequest)]
public sealed class JoinSceneNotifyConfirmRequest : IMessage<JoinSceneNotifyConfirmRequest>, IMessage, IEquatable<JoinSceneNotifyConfirmRequest>, IDeepCloneable<JoinSceneNotifyConfirmRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneTraceIdFieldNumber = 12;

	private long sceneTraceId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SceneTraceId
	{
		get
		{
			return sceneTraceId_;
		}
		set
		{
			sceneTraceId_ = value;
		}
	}

	public static JoinSceneNotifyConfirmRequest Create()
	{
		return new JoinSceneNotifyConfirmRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotifyConfirmRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotifyConfirmRequest(JoinSceneNotifyConfirmRequest other)
		: this()
	{
		sceneTraceId_ = other.sceneTraceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinSceneNotifyConfirmRequest Clone()
	{
		return new JoinSceneNotifyConfirmRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JoinSceneNotifyConfirmRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JoinSceneNotifyConfirmRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SceneTraceId != other.SceneTraceId)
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
		if (SceneTraceId != 0L)
		{
			num ^= SceneTraceId.GetHashCode();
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
		if (SceneTraceId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(SceneTraceId);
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
		if (SceneTraceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SceneTraceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JoinSceneNotifyConfirmRequest other)
	{
		if (other != null)
		{
			if (other.SceneTraceId != 0L)
			{
				SceneTraceId = other.SceneTraceId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			if (num != 96)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				SceneTraceId = input.ReadInt64();
			}
		}
	}
}
