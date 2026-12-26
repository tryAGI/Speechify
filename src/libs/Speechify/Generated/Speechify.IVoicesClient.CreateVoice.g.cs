#nullable enable

namespace Speechify
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetVoice> CreateVoiceAsync(

            global::Speechify.CreateVoiceRequest request,
            string? idempotencyKey = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.GetVoice>> CreateVoiceAsResponseAsync(

            global::Speechify.CreateVoiceRequest request,
            string? idempotencyKey = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="avatar">
        /// A picture for the voice.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetVoice> CreateVoiceAsync(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            byte[] sample,
            string samplename,
            string consentChallengeId,
            byte[] consentRecording,
            string consentRecordingname,
            string? idempotencyKey = default,
            string? locale = default,
            byte[]? avatar = default,
            string? avatarname = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="avatar">
        /// A picture for the voice.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetVoice> CreateVoiceAsync(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            global::System.IO.Stream sample,
            string samplename,
            string consentChallengeId,
            global::System.IO.Stream consentRecording,
            string consentRecordingname,
            string? idempotencyKey = default,
            string? locale = default,
            global::System.IO.Stream? avatar = default,
            string? avatarname = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="avatar">
        /// A picture for the voice.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.GetVoice>> CreateVoiceAsResponseAsync(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            global::System.IO.Stream sample,
            string samplename,
            string consentChallengeId,
            global::System.IO.Stream consentRecording,
            string consentRecordingname,
            string? idempotencyKey = default,
            string? locale = default,
            global::System.IO.Stream? avatar = default,
            string? avatarname = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// The memory to send as the multipart 'sample' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="avatar">
        /// The memory to send as the multipart 'avatar' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The memory to send as the multipart 'consent_recording' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetVoice> CreateVoiceAsync(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            global::System.ReadOnlyMemory<byte> sample,
            string samplename,
            string consentChallengeId,
            global::System.ReadOnlyMemory<byte> consentRecording,
            string consentRecordingname,
            string? idempotencyKey = default,
            string? locale = default,
            global::System.ReadOnlyMemory<byte>? avatar = default,
            string? avatarname = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Clone a voice from 10 to 30 seconds of speech, with proof that the speaker agrees.<br/>
        /// 1. Create a challenge with `POST /v1/voices/consent-challenges` and show its<br/>
        ///    `phrase` to the speaker.<br/>
        /// 2. Record them reading it aloud.<br/>
        /// 3. Send that recording as `consent_recording`, with `consent_challenge_id` and your<br/>
        ///    `sample`.<br/>
        /// We check that the words match the phrase and that it is the same person as in the<br/>
        /// sample, and we keep the recording as proof of consent. A challenge works once and<br/>
        /// only for a short time.<br/>
        /// The clone belongs to your workspace. It works on `simba-3.5` and `simba-3.0`, and an<br/>
        /// English one on `simba-3.2`. The old `consent` field with a name and email is refused<br/>
        /// with `400 consent_verification_required`.<br/>
        /// Some places do not allow voice cloning. A request from there gets `403<br/>
        /// voice_cloning_unavailable_in_region` and does not use up the challenge. We go by the<br/>
        /// IP address that sends the request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// The sequence to send as the multipart 'sample' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="avatar">
        /// The sequence to send as the multipart 'avatar' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The sequence to send as the multipart 'consent_recording' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetVoice> CreateVoiceAsync(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            global::System.Buffers.ReadOnlySequence<byte> sample,
            string samplename,
            string consentChallengeId,
            global::System.Buffers.ReadOnlySequence<byte> consentRecording,
            string consentRecordingname,
            string? idempotencyKey = default,
            string? locale = default,
            global::System.Buffers.ReadOnlySequence<byte>? avatar = default,
            string? avatarname = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}