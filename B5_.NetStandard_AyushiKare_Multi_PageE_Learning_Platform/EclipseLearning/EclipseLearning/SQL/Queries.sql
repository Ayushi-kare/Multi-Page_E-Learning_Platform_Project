 -- ECLIPSE LEARNING - SQL QUERIES
   

  -- 1. BASIC QUERIES: SELECT, WHERE, ORDER BY
   
  -- All courses ordered by title
   
  SELECT CourseId, Title, Description, CreatedAt
   
  FROM Courses
   
  ORDER BY Title ASC;
   
  -- All lessons for a specific course
   
  SELECT LessonId, Title, Content, OrderIndex
   
  FROM Lessons
   
  WHERE CourseId = 1
   
  ORDER BY OrderIndex ASC;
   
  -- Users registered after a date
   
  SELECT UserId, FullName, Email, CreatedAt
   
  FROM Users
   
  WHERE CreatedAt > '2025-01-01'
   
  ORDER BY CreatedAt DESC;
   
  -- 2. JOINS: INNER JOIN, LEFT JOIN
   
  -- Courses with creator names (INNER JOIN)
   
  SELECT c.CourseId, c.Title, c.Description, u.FullName AS CreatedBy,
  c.CreatedAt
   
  FROM Courses c
   
  INNER JOIN Users u ON c.CreatedBy = u.UserId
   
  ORDER BY c.CreatedAt DESC;
   
  -- All users with their quiz results (LEFT JOIN - shows users without
  results)
   
  SELECT u.UserId, u.FullName, u.Email,
   
  r.Score, r.TotalQuestions, r.AttemptDate
   
  FROM Users u
   
  LEFT JOIN Results r ON u.UserId = r.UserId
   
  ORDER BY u.FullName;
   
  -- Lessons with course title (INNER JOIN)
   
  SELECT l.LessonId, l.Title AS LessonTitle, c.Title AS CourseName,
  l.OrderIndex
   
  FROM Lessons l
   
  INNER JOIN Courses c ON l.CourseId = c.CourseId
   
  ORDER BY c.Title, l.OrderIndex;
   
  -- 3. AGGREGATION: GROUP BY, COUNT, AVG
   
  -- Number of lessons per course
   
  SELECT c.Title, COUNT(l.LessonId) AS LessonCount
   
  FROM Courses c
   
  LEFT JOIN Lessons l ON c.CourseId = l.CourseId
   
  GROUP BY c.CourseId, c.Title
   
  ORDER BY LessonCount DESC;
   
  -- Average score per quiz
   
  SELECT q.Title AS QuizTitle,
   
  COUNT(r.ResultId) AS Attempts,
   
  AVG(CAST(r.Score AS FLOAT)) AS AvgScore,
   
  AVG(CAST(r.Score AS FLOAT) / r.TotalQuestions * 100) AS AvgPercent
   
  FROM Quizzes q
   
  LEFT JOIN Results r ON q.QuizId = r.QuizId
   
  GROUP BY q.QuizId, q.Title
   
  ORDER BY AvgPercent DESC;
   
  -- 4. SUBQUERIES: Users scoring above average
   
  -- Users with above-average quiz scores
   
  SELECT u.UserId, u.FullName, AVG(r.Score) AS AvgScore
   
  FROM Users u
   
  INNER JOIN Results r ON u.UserId = r.UserId
   
  GROUP BY u.UserId, u.FullName
   
  HAVING AVG(r.Score) > (
   
  SELECT AVG(CAST(Score AS FLOAT)) FROM Results
   
  );
   
  -- Best quiz result for each user
   
  SELECT u.FullName, q.Title AS QuizTitle, r.Score, r.TotalQuestions
   
  FROM Results r
   
  INNER JOIN Users u ON r.UserId = u.UserId
   
  INNER JOIN Quizzes q ON r.QuizId = q.QuizId
   
  WHERE r.Score = (
   
  SELECT MAX(r2.Score) FROM Results r2 WHERE r2.UserId = r.UserId
   
  );
   
  -- 5. SET OPERATORS: UNION
   
  -- All people (Users) and their role --- learners + admins combined
  view
   
  SELECT UserId AS Id, FullName AS Name, Email, 'Learner' AS Role FROM
  Users
   
  UNION
   
  SELECT UserId, FullName, Email, 'Admin' FROM Users WHERE Email LIKE
  '%admin%';
   
  -- Courses with lessons UNION courses without lessons
   
  SELECT c.Title, 'Has Lessons' AS Status
   
  FROM Courses c
   
  INNER JOIN Lessons l ON c.CourseId = l.CourseId
   
  UNION
   
  SELECT c.Title, 'No Lessons'
   
  FROM Courses c
   
  LEFT JOIN Lessons l ON c.CourseId = l.CourseId
   
  WHERE l.LessonId IS NULL;
   
  -- 6. DML: INSERT, UPDATE, DELETE
   
  -- INSERT new user
   
  INSERT INTO Users (FullName, Email, PasswordHash, CreatedAt)
   
  VALUES ('Test Student', 'test@eclipse.com',
  'hashed_password_here', GETUTCDATE());
   
  -- INSERT new course
   
  INSERT INTO Courses (Title, Description, CreatedBy, CreatedAt)
   
  VALUES ('React Fundamentals', 'Learn React from scratch', 1,
  GETUTCDATE());
   
  -- UPDATE user email
   
  UPDATE Users
   
  SET Email = 'newemail@eclipse.com'
   
  WHERE UserId = 1;
   
  -- UPDATE lesson content
   
  UPDATE Lessons
   
  SET Content = 'Updated content here', Title = 'Updated Title'
   
  WHERE LessonId = 1;
   
  -- DELETE a result
   
  DELETE FROM Results WHERE ResultId = 1;
   
  -- DELETE all results for a quiz (before deleting quiz)
   
  DELETE FROM Results WHERE QuizId = 5;
