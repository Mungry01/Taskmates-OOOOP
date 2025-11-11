using Microsoft.EntityFrameworkCore;
using TaskMates.Data;
using TaskMates.Data.Entities;
using TaskMates.Models;

namespace TaskMates.Services
{
    public class DatabaseDataService : IDataService
    {
        private readonly TaskMatesDbContext _context;
        private readonly ILogger<DatabaseDataService>? _logger;

        public DatabaseDataService(TaskMatesDbContext context, ILogger<DatabaseDataService>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        // Helper methods for converting between C# models and database entities
        private Idea ToIdea(IdeasDb db)
        {
            return new Idea
            {
                Id = db.IdeasID.ToString(),
                Title = db.IdeasTitle,
                Description = db.IdeasDescription,
                Course = db.IdeasCourse,
                Author = db.IdeasAuthor,
                CreatedDate = db.IdeasCreatedDate,
                Likes = db.IdeasLikes,
                Volunteers = db.IdeasVolunteers,
                EndorsedBy = string.IsNullOrEmpty(db.IdeaEndorsedBy) ? null : db.IdeaEndorsedBy,
                CommentIds = ParseCommaSeparatedString(db.IdeasCommentID.ToString()),
                LikedBy = ParseCommaSeparatedString(db.IdeasLikedby),
                VolunteeredBy = ParseCommaSeparatedString(db.IdeasVolunteeredBy),
                ImageUrls = ParseCommaSeparatedString(db.IdeasImages)
            };
        }

        private IdeasDb ToIdeasDb(Idea idea)
        {
            int id = 0;
            int.TryParse(idea.Id, out id);

            return new IdeasDb
            {
                IdeasID = id,
                IdeasTitle = idea.Title,
                IdeasDescription = idea.Description,
                IdeasCourse = idea.Course,
                IdeasAuthor = idea.Author,
                IdeasCreatedDate = idea.CreatedDate,
                IdeasLikes = idea.Likes,
                IdeasVolunteers = idea.Volunteers,
                IdeaEndorsedBy = idea.EndorsedBy ?? string.Empty,
                IdeasIsEndorsed = idea.IsEndorsed,
                IdeasCommentID = idea.CommentIds.Count > 0 ? int.TryParse(idea.CommentIds[0], out int commentId) ? commentId : 0 : 0,
                IdeasLikedby = string.Join(",", idea.LikedBy),
                IdeasVolunteeredBy = string.Join(",", idea.VolunteeredBy),
                IdeasImages = string.Join(",", idea.ImageUrls)
            };
        }

        private Event ToEvent(EventsDb db)
        {
            return new Event
            {
                Id = db.EventsID.ToString(),
                Title = db.EventsTitle,
                Description = db.EventsDescription,
                Author = db.EventsAuthor,
                CreatedDate = db.EventsCreatedDate,
                ProposedDate = db.EventsProposedDate,
                ExpectedParticipants = db.EventsParticipants,
                Likes = db.EventsLikes,
                Status = (EventStatus)db.EventsStatus,
                EndorsedBy = string.IsNullOrEmpty(db.EventsEndorsedBy) ? null : db.EventsEndorsedBy,
                CommentIds = ParseCommaSeparatedString(db.EventsCommentIDs.ToString()),
                LikedBy = ParseCommaSeparatedString(db.EventsLikedBy),
                IsFacultyChosen = db.EventsIsFacultyChosen
            };
        }

        private EventsDb ToEventsDb(Event eventItem)
        {
            int id = 0;
            int.TryParse(eventItem.Id, out id);

            return new EventsDb
            {
                EventsID = id,
                EventsTitle = eventItem.Title,
                EventsDescription = eventItem.Description,
                EventsAuthor = eventItem.Author,
                EventsCreatedDate = eventItem.CreatedDate,
                EventsProposedDate = eventItem.ProposedDate,
                EventsParticipants = eventItem.ExpectedParticipants,
                EventsLikes = eventItem.Likes,
                EventsStatus = (int)eventItem.Status,
                EventsEndorsedBy = eventItem.EndorsedBy ?? string.Empty,
                EventsIsEndorsed = eventItem.IsEndorsed,
                EventsCommentIDs = eventItem.CommentIds.Count > 0 ? int.TryParse(eventItem.CommentIds[0], out int commentId) ? commentId : 0 : 0,
                EventsLikedBy = string.Join(",", eventItem.LikedBy),
                EventsIsFacultyChosen = eventItem.IsFacultyChosen
            };
        }

        private UserProfile ToUserProfile(ProfileDb db)
        {
            return new UserProfile
            {
                Id = db.ProfileID.ToString(),
                Username = db.ProfileUsername,
                Password = db.ProfilePassword,
                Name = db.ProfileName,
                Email = db.ProfileEmail,
                Role = db.ProfileRole,
                Position = db.ProfilePosition,
                DateJoined = db.ProfileDateJoined,
                SubmittedIdeaIds = ParseCommaSeparatedString(db.ProfileSubmittedIdeaIDs),
                SubmittedEventIds = ParseCommaSeparatedString(db.ProfileSubmittedEventIDs),
                VolunteerHistory = ParseCommaSeparatedString(db.ProfileVolunteerHistory),
                EndorsedIdeaIds = ParseCommaSeparatedString(db.ProfileEndorsedIdeaIDs),
                EndorsedEventIds = ParseCommaSeparatedString(db.ProfileEndorsedEventIDs),
                TotalEventsManaged = db.ProfileTotalEventsManaged,
                TotalIdeasManaged = db.ProfileTotalIdeasManaged
            };
        }

        private ProfileDb ToProfileDb(UserProfile profile)
        {
            int id = 0;
            int.TryParse(profile.Id, out id);

            return new ProfileDb
            {
                ProfileID = id,
                ProfileUsername = profile.Username,
                ProfilePassword = profile.Password,
                ProfileName = profile.Name,
                ProfileEmail = profile.Email,
                ProfileRole = profile.Role,
                ProfilePosition = profile.Position,
                ProfileDateJoined = profile.DateJoined,
                ProfileSubmittedIdeaIDs = string.Join(",", profile.SubmittedIdeaIds),
                ProfileSubmittedEventIDs = string.Join(",", profile.SubmittedEventIds),
                ProfileVolunteerHistory = string.Join(",", profile.VolunteerHistory),
                ProfileEndorsedIdeaIDs = string.Join(",", profile.EndorsedIdeaIds),
                ProfileEndorsedEventIDs = string.Join(",", profile.EndorsedEventIds),
                ProfileTotalEventsManaged = profile.TotalEventsManaged,
                ProfileTotalIdeasManaged = profile.TotalIdeasManaged
            };
        }

        private List<string> ParseCommaSeparatedString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();

            return value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();
        }

        // Ideas
        public async Task<List<Idea>> GetAllIdeasAsync()
        {
            try
            {
                var ideas = await _context.IdeasDb
                    .OrderByDescending(i => i.IdeasCreatedDate)
                    .ToListAsync();

                return ideas.Select(ToIdea).ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting all ideas");
                return new List<Idea>();
            }
        }

        public async Task<Idea?> GetIdeaByIdAsync(string id)
        {
            try
            {
                if (!int.TryParse(id, out int ideaId))
                    return null;

                var db = await _context.IdeasDb.FindAsync(ideaId);
                return db == null ? null : ToIdea(db);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting idea by id: {Id}", id);
                return null;
            }
        }

        public async Task<Idea> CreateIdeaAsync(Idea idea)
        {
            try
            {
                if (idea == null)
                    throw new ArgumentNullException(nameof(idea));

                // Get the maximum ID and calculate the next one
                var maxId = await _context.IdeasDb.MaxAsync(i => (int?)i.IdeasID) ?? 0;
                var nextId = maxId + 1;

                var db = new IdeasDb
                {
                    IdeasID = nextId, // Manually set the next ID
                    IdeasTitle = (idea.Title ?? string.Empty).Length > 100 ? (idea.Title ?? string.Empty).Substring(0, 100) : (idea.Title ?? string.Empty),
                    IdeasDescription = (idea.Description ?? string.Empty).Length > 100 ? (idea.Description ?? string.Empty).Substring(0, 100) : (idea.Description ?? string.Empty),
                    IdeasCourse = (idea.Course ?? string.Empty).Length > 50 ? (idea.Course ?? string.Empty).Substring(0, 50) : (idea.Course ?? string.Empty),
                    IdeasAuthor = (idea.Author ?? string.Empty).Length > 100 ? (idea.Author ?? string.Empty).Substring(0, 100) : (idea.Author ?? string.Empty),
                    IdeasCreatedDate = idea.CreatedDate.Date, // Use Date only to match database type
                    IdeasLikes = idea.Likes,
                    IdeasVolunteers = idea.Volunteers,
                    IdeaEndorsedBy = (idea.EndorsedBy ?? string.Empty).Length > 100 ? (idea.EndorsedBy ?? string.Empty).Substring(0, 100) : (idea.EndorsedBy ?? string.Empty),
                    IdeasIsEndorsed = idea.IsEndorsed,
                    IdeasCommentID = 0,
                    IdeasLikedby = string.Join(",", idea.LikedBy ?? new List<string>()).Length > 50 ? string.Join(",", idea.LikedBy ?? new List<string>()).Substring(0, 50) : string.Join(",", idea.LikedBy ?? new List<string>()),
                    IdeasVolunteeredBy = string.Join(",", idea.VolunteeredBy ?? new List<string>()).Length > 50 ? string.Join(",", idea.VolunteeredBy ?? new List<string>()).Substring(0, 50) : string.Join(",", idea.VolunteeredBy ?? new List<string>()),
                    IdeasImages = string.Join(",", idea.ImageUrls ?? new List<string>()).Length > 50 ? string.Join(",", idea.ImageUrls ?? new List<string>()).Substring(0, 50) : string.Join(",", idea.ImageUrls ?? new List<string>())
                };

                _context.IdeasDb.Add(db);
                await _context.SaveChangesAsync();

                idea.Id = db.IdeasID.ToString();
                return idea;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating idea");
                throw;
            }
        }

        public async Task<bool> DeleteIdeaAsync(string id)
        {
            try
            {
                if (!int.TryParse(id, out int ideaId))
                    return false;

                var db = await _context.IdeasDb.FindAsync(ideaId);
                if (db == null)
                    return false;

                _context.IdeasDb.Remove(db);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error deleting idea: {Id}", id);
                return false;
            }
        }

        public async Task<bool> LikeIdeaAsync(string ideaId, string userName)
        {
            try
            {
                if (!int.TryParse(ideaId, out int id))
                    return false;

                var db = await _context.IdeasDb.FindAsync(id);
                if (db == null)
                    return false;

                var likedBy = ParseCommaSeparatedString(db.IdeasLikedby);
                if (!likedBy.Contains(userName))
                {
                    likedBy.Add(userName);
                    db.IdeasLikes++;
                }
                else
                {
                    likedBy.Remove(userName);
                    db.IdeasLikes--;
                }

                db.IdeasLikedby = string.Join(",", likedBy);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error liking idea: {IdeaId}", ideaId);
                return false;
            }
        }

        public async Task<bool> VolunteerForIdeaAsync(string ideaId, string userName)
        {
            try
            {
                if (!int.TryParse(ideaId, out int id))
                    return false;

                var db = await _context.IdeasDb.FindAsync(id);
                if (db == null)
                    return false;

                var volunteeredBy = ParseCommaSeparatedString(db.IdeasVolunteeredBy);
                if (!volunteeredBy.Contains(userName))
                {
                    volunteeredBy.Add(userName);
                    db.IdeasVolunteers++;
                }
                else
                {
                    volunteeredBy.Remove(userName);
                    db.IdeasVolunteers--;
                }

                db.IdeasVolunteeredBy = string.Join(",", volunteeredBy);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error volunteering for idea: {IdeaId}", ideaId);
                return false;
            }
        }

        public async Task<bool> EndorseIdeaAsync(string ideaId, string facultyName)
        {
            try
            {
                if (!int.TryParse(ideaId, out int id))
                    return false;

                var db = await _context.IdeasDb.FindAsync(id);
                if (db == null)
                    return false;

                if (db.IdeaEndorsedBy == facultyName)
                {
                    db.IdeaEndorsedBy = string.Empty;
                    db.IdeasIsEndorsed = false;
                }
                else
                {
                    db.IdeaEndorsedBy = facultyName;
                    db.IdeasIsEndorsed = true;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error endorsing idea: {IdeaId}", ideaId);
                return false;
            }
        }

        // Events
        public async Task<List<Event>> GetAllEventsAsync()
        {
            try
            {
                var events = await _context.EventsDb
                    .OrderByDescending(e => e.EventsCreatedDate)
                    .ToListAsync();

                return events.Select(ToEvent).ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting all events");
                return new List<Event>();
            }
        }

        public async Task<Event?> GetEventByIdAsync(string id)
        {
            try
            {
                if (!int.TryParse(id, out int eventId))
                    return null;

                var db = await _context.EventsDb.FindAsync(eventId);
                return db == null ? null : ToEvent(db);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting event by id: {Id}", id);
                return null;
            }
        }

        public async Task<Event> CreateEventAsync(Event eventItem)
        {
            try
            {
                if (eventItem == null)
                    throw new ArgumentNullException(nameof(eventItem));

                // Get the maximum ID and calculate the next one
                var maxId = await _context.EventsDb.MaxAsync(e => (int?)e.EventsID) ?? 0;
                var nextId = maxId + 1;

                var db = new EventsDb
                {
                    EventsID = nextId, // Manually set the next ID
                    EventsTitle = (eventItem.Title ?? string.Empty).Length > 100 ? (eventItem.Title ?? string.Empty).Substring(0, 100) : (eventItem.Title ?? string.Empty),
                    EventsDescription = (eventItem.Description ?? string.Empty).Length > 100 ? (eventItem.Description ?? string.Empty).Substring(0, 100) : (eventItem.Description ?? string.Empty),
                    EventsAuthor = (eventItem.Author ?? string.Empty).Length > 100 ? (eventItem.Author ?? string.Empty).Substring(0, 100) : (eventItem.Author ?? string.Empty),
                    EventsCreatedDate = eventItem.CreatedDate.Date, // Use Date only to match database type
                    EventsProposedDate = eventItem.ProposedDate?.Date,
                    EventsParticipants = eventItem.ExpectedParticipants,
                    EventsLikes = eventItem.Likes,
                    EventsStatus = (int)eventItem.Status,
                    EventsEndorsedBy = (eventItem.EndorsedBy ?? string.Empty).Length > 100 ? (eventItem.EndorsedBy ?? string.Empty).Substring(0, 100) : (eventItem.EndorsedBy ?? string.Empty),
                    EventsIsEndorsed = eventItem.IsEndorsed,
                    EventsCommentIDs = 0,
                    EventsLikedBy = string.Join(",", eventItem.LikedBy ?? new List<string>()).Length > 100 ? string.Join(",", eventItem.LikedBy ?? new List<string>()).Substring(0, 100) : string.Join(",", eventItem.LikedBy ?? new List<string>()),
                    EventsIsFacultyChosen = eventItem.IsFacultyChosen
                };

                _context.EventsDb.Add(db);
                await _context.SaveChangesAsync();

                eventItem.Id = db.EventsID.ToString();
                return eventItem;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating event");
                throw;
            }
        }

        public async Task<bool> DeleteEventAsync(string id)
        {
            try
            {
                if (!int.TryParse(id, out int eventId))
                    return false;

                var db = await _context.EventsDb.FindAsync(eventId);
                if (db == null)
                    return false;

                _context.EventsDb.Remove(db);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error deleting event: {Id}", id);
                return false;
            }
        }

        public async Task<bool> LikeEventAsync(string eventId, string userName)
        {
            try
            {
                if (!int.TryParse(eventId, out int id))
                    return false;

                var db = await _context.EventsDb.FindAsync(id);
                if (db == null)
                    return false;

                var likedBy = ParseCommaSeparatedString(db.EventsLikedBy);
                if (!likedBy.Contains(userName))
                {
                    likedBy.Add(userName);
                    db.EventsLikes++;
                }
                else
                {
                    likedBy.Remove(userName);
                    db.EventsLikes--;
                }

                db.EventsLikedBy = string.Join(",", likedBy);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error liking event: {EventId}", eventId);
                return false;
            }
        }

        public async Task<bool> UpdateEventStatusAsync(string eventId, EventStatus status)
        {
            try
            {
                if (!int.TryParse(eventId, out int id))
                    return false;

                var db = await _context.EventsDb.FindAsync(id);
                if (db == null)
                    return false;

                db.EventsStatus = (int)status;
                _context.EventsDb.Update(db);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error updating event status: {EventId}", eventId);
                return false;
            }
        }

        public async Task<bool> SetFacultyChosenAsync(string eventId, bool isFacultyChosen)
        {
            try
            {
                if (!int.TryParse(eventId, out int id))
                    return false;

                var db = await _context.EventsDb.FindAsync(id);
                if (db == null)
                    return false;

                db.EventsIsFacultyChosen = isFacultyChosen;
                _context.EventsDb.Update(db);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error setting faculty chosen: {EventId}", eventId);
                return false;
            }
        }

        // Comments - Store in database
        private Comment ToComment(CommentsDb db)
        {
            return new Comment
            {
                Id = db.CommentsID.ToString(),
                Content = db.CommentsContent,
                AuthorName = db.CommentsAuthorName,
                AuthorRole = db.CommentsAuthorRole,
                CreatedDate = db.CommentsCreatedDate,
                ItemId = db.CommentsItemID,
                ItemType = db.CommentsItemType
            };
        }

        private CommentsDb ToCommentsDb(Comment comment)
        {
            int id = 0;
            int.TryParse(comment.Id, out id);

            return new CommentsDb
            {
                CommentsID = id,
                CommentsContent = comment.Content ?? string.Empty,
                CommentsAuthorName = comment.AuthorName ?? string.Empty,
                CommentsAuthorRole = comment.AuthorRole ?? string.Empty,
                CommentsCreatedDate = comment.CreatedDate,
                CommentsItemID = comment.ItemId ?? string.Empty,
                CommentsItemType = comment.ItemType ?? string.Empty
            };
        }

        public async Task<List<Comment>> GetCommentsForItemAsync(string itemId)
        {
            try
            {
                var comments = await _context.CommentsDb
                    .Where(c => c.CommentsItemID == itemId)
                    .OrderBy(c => c.CommentsAuthorRole == "faculty" ? 0 : 1)
                    .ThenByDescending(c => c.CommentsCreatedDate)
                    .ToListAsync();

                return comments.Select(ToComment).ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting comments for item: {ItemId}", itemId);
                return new List<Comment>();
            }
        }

        public async Task<Comment> CreateCommentAsync(Comment comment)
        {
            try
            {
                if (comment == null)
                    throw new ArgumentNullException(nameof(comment));

                // Get the maximum ID and calculate the next one
                var maxId = await _context.CommentsDb.MaxAsync(c => (int?)c.CommentsID) ?? 0;
                var nextId = maxId + 1;

                var db = new CommentsDb
                {
                    CommentsID = nextId, // Manually set the next ID
                    CommentsContent = comment.Content ?? string.Empty,
                    CommentsAuthorName = comment.AuthorName ?? string.Empty,
                    CommentsAuthorRole = comment.AuthorRole ?? string.Empty,
                    CommentsCreatedDate = comment.CreatedDate,
                    CommentsItemID = comment.ItemId ?? string.Empty,
                    CommentsItemType = comment.ItemType ?? string.Empty
                };

                _context.CommentsDb.Add(db);
                await _context.SaveChangesAsync();

                comment.Id = db.CommentsID.ToString();
                return comment;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating comment");
                throw;
            }
        }

        // User Profiles
        public async Task<UserProfile?> GetUserProfileAsync(string userName)
        {
            try
            {
                var db = await _context.ProfileDb
                    .FirstOrDefaultAsync(p => p.ProfileUsername == userName || p.ProfileName == userName);

                return db == null ? null : ToUserProfile(db);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting user profile: {UserName}", userName);
                return null;
            }
        }

        public async Task<UserProfile> CreateOrUpdateUserProfileAsync(UserProfile profile)
        {
            try
            {
                int id = 0;
                int.TryParse(profile.Id, out id);

                ProfileDb? db;
                if (id > 0)
                {
                    db = await _context.ProfileDb.FindAsync(id);
                }
                else
                {
                    db = await _context.ProfileDb
                        .FirstOrDefaultAsync(p => p.ProfileUsername == profile.Username);
                }

                if (db == null)
                {
                    // Create new - get the maximum ID and calculate the next one
                    var maxId = await _context.ProfileDb.MaxAsync(p => (int?)p.ProfileID) ?? 0;
                    var nextId = maxId + 1;
                    
                    db = ToProfileDb(profile);
                    db.ProfileID = nextId; // Manually set the next ID
                    _context.ProfileDb.Add(db);
                }
                else
                {
                    // Update existing
                    db.ProfileUsername = profile.Username;
                    db.ProfilePassword = profile.Password;
                    db.ProfileName = profile.Name;
                    db.ProfileEmail = profile.Email;
                    db.ProfileRole = profile.Role;
                    db.ProfilePosition = profile.Position;
                    db.ProfileDateJoined = profile.DateJoined;
                    db.ProfileSubmittedIdeaIDs = string.Join(",", profile.SubmittedIdeaIds);
                    db.ProfileSubmittedEventIDs = string.Join(",", profile.SubmittedEventIds);
                    db.ProfileVolunteerHistory = string.Join(",", profile.VolunteerHistory);
                    db.ProfileEndorsedIdeaIDs = string.Join(",", profile.EndorsedIdeaIds);
                    db.ProfileEndorsedEventIDs = string.Join(",", profile.EndorsedEventIds);
                    db.ProfileTotalEventsManaged = profile.TotalEventsManaged;
                    db.ProfileTotalIdeasManaged = profile.TotalIdeasManaged;
                    _context.ProfileDb.Update(db);
                }

                await _context.SaveChangesAsync();
                profile.Id = db.ProfileID.ToString();
                return profile;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating/updating user profile");
                throw;
            }
        }
    }
}

