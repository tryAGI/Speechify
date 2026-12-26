#nullable enable

namespace Speechify
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Create Consent Challenge<br/>
        /// Start the consent check for a voice clone. You get a `phrase` for the speaker to<br/>
        /// read aloud and an `id`. Show the phrase exactly as it is, record the speaker, and<br/>
        /// send the recording and the `id` to `POST /v1/voices`.<br/>
        /// A challenge works once, only in your workspace, and until `expires_at`. Create it<br/>
        /// when the speaker is ready, not earlier.<br/>
        /// You can create a few dozen an hour. On a `429`, wait as long as `Retry-After` says:<br/>
        /// it can be most of an hour. `RateLimit-*` shows what is left, and is absent when<br/>
        /// another limit refused you.<br/>
        /// Where voice cloning is not allowed, this returns `403<br/>
        /// voice_cloning_unavailable_in_region`. We go by the IP address that sends the<br/>
        /// request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ConsentChallenge> CreateVoiceConsentChallengeAsync(

            global::Speechify.CreateConsentChallengeRequest request,
            string? idempotencyKey = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Consent Challenge<br/>
        /// Start the consent check for a voice clone. You get a `phrase` for the speaker to<br/>
        /// read aloud and an `id`. Show the phrase exactly as it is, record the speaker, and<br/>
        /// send the recording and the `id` to `POST /v1/voices`.<br/>
        /// A challenge works once, only in your workspace, and until `expires_at`. Create it<br/>
        /// when the speaker is ready, not earlier.<br/>
        /// You can create a few dozen an hour. On a `429`, wait as long as `Retry-After` says:<br/>
        /// it can be most of an hour. `RateLimit-*` shows what is left, and is absent when<br/>
        /// another limit refused you.<br/>
        /// Where voice cloning is not allowed, this returns `403<br/>
        /// voice_cloning_unavailable_in_region`. We go by the IP address that sends the<br/>
        /// request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ConsentChallenge>> CreateVoiceConsentChallengeAsResponseAsync(

            global::Speechify.CreateConsentChallengeRequest request,
            string? idempotencyKey = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Consent Challenge<br/>
        /// Start the consent check for a voice clone. You get a `phrase` for the speaker to<br/>
        /// read aloud and an `id`. Show the phrase exactly as it is, record the speaker, and<br/>
        /// send the recording and the `id` to `POST /v1/voices`.<br/>
        /// A challenge works once, only in your workspace, and until `expires_at`. Create it<br/>
        /// when the speaker is ready, not earlier.<br/>
        /// You can create a few dozen an hour. On a `429`, wait as long as `Retry-After` says:<br/>
        /// it can be most of an hour. `RateLimit-*` shows what is left, and is absent when<br/>
        /// another limit refused you.<br/>
        /// Where voice cloning is not allowed, this returns `403<br/>
        /// voice_cloning_unavailable_in_region`. We go by the IP address that sends the<br/>
        /// request, which is your server's.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Example: a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="fullName">
        /// The full name of the person who agrees to be cloned. We keep it with the consent<br/>
        /// recording, and it cannot be changed later. At most 120 bytes: 120 Latin letters,<br/>
        /// or about 40 Chinese, Japanese or Korean characters. A longer name returns<br/>
        /// `validation_failed` with its length.<br/>
        /// Example: Jane Doe
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ConsentChallenge> CreateVoiceConsentChallengeAsync(
            string fullName,
            string? idempotencyKey = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}