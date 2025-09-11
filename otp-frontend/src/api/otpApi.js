import axios from "axios";

const API_BASE_URL = "https://localhost:7000/api/otp";

export const generateOtp = async (userId) => {
  return axios.post(
    `${API_BASE_URL}/generate`,
    JSON.stringify(userId),
    {
      headers: {
        "Content-Type": "application/json",
      },
    }
  );
};

export const validateOtp = async (userId, otp) => {
  return axios.post(
    `${API_BASE_URL}/validate`,
    { userId, otp },
    {
      headers: {
        "Content-Type": "application/json",
      },
    }
  );
};
