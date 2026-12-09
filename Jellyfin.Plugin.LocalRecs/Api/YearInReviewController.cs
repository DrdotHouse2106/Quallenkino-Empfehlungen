using System;
using Jellyfin.Plugin.LocalRecs.YearInReview;
using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.LocalRecs.Api
{
    /// <summary>
    /// „Dein Kinojahr“: Jahresrückblick des angemeldeten Benutzers. Private Daten – es zählt immer der Benutzer des Tokens.
    /// </summary>
    [ApiController]
    [Route("LocalRecs")]
    [Authorize]
    public class YearInReviewController : ControllerBase
    {
        private readonly YearInReviewService _service;
        private readonly IUserManager _userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="YearInReviewController"/> class.
        /// </summary>
        /// <param name="service">Year in review.</param>
        /// <param name="userManager">User manager.</param>
        public YearInReviewController(YearInReviewService service, IUserManager userManager)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        /// <summary>
        /// Gets the review of a year for the signed-in user: hours, movies, episodes, series, top genres, titles and actors,
        /// busiest month, longest streak and first title. Without enough data <c>available</c> is false.
        /// </summary>
        /// <param name="year">The year; without it the current one, in January the one before.</param>
        /// <param name="utcOffsetMinutes">Offset of the app's time zone in minutes, optional (decides year, month and day).</param>
        /// <param name="timeZone">IANA time zone of the app (e.g. Europe/Berlin), optional.</param>
        /// <returns>The review.</returns>
        [HttpGet("YearInReview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<YearInReviewResult> Get([FromQuery] int? year = null, [FromQuery] int? utcOffsetMinutes = null, [FromQuery] string? timeZone = null)
        {
            var user = RequestUser.ResolveSelf(this, _userManager);
            if (user == null)
            {
                return RequestUser.Missing(this);
            }

            Response.Headers.CacheControl = "no-store";
            return _service.Get(user, year, utcOffsetMinutes, timeZone);
        }
    }
}
