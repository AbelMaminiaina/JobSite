# MongoDB Database Configuration

## Setup Instructions

1. Install MongoDB locally or use MongoDB Atlas (cloud)
2. Create a database named `jobsite`
3. Update the connection string in your backend configuration

## Connection String Format

Local MongoDB:
```
mongodb://localhost:27017/jobsite
```

MongoDB Atlas:
```
mongodb+srv://<username>:<password>@cluster.mongodb.net/jobsite
```

## Collections

- `jobs` - Job listings
- `users` - User accounts
- `companies` - Company profiles
- `applications` - Job applications
