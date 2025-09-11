import React, { useState } from "react";
import { generateOtp, validateOtp } from "../api/otpApi";
import toast from "react-hot-toast";
import "./OtpForm.css";

const OtpForm = () => {
  const [userId, setUserId] = useState("");
  const [otp, setOtp] = useState("");
  const [loading, setLoading] = useState(false);

  const handleGenerateOtp = async () => {
    if (!userId.trim()) {
      toast.error("Please enter a User ID first.");
      return;
    }
    try {
      setLoading(true);
      const response = await generateOtp(userId);
      const { otp: generatedOtp, message } = response.data;
      toast.success(`${message} OTP: ${generatedOtp}`, { duration: 30000 });
    } catch (error) {
      console.error(error);
      toast.error(error.response?.data || "Failed to generate OTP");
    } finally {
      setLoading(false);
    }
  };

  const handleValidateOtp = async () => {
    if (!userId.trim() || !otp.trim()) {
      toast.error("Please enter both User ID and OTP.");
      return;
    }
    try {
      const response = await validateOtp(userId, otp);
      toast.success(response.data);
    } catch (error) {
      toast.error(error.response?.data || "OTP is invalid or expired.");
    }
  };

  return (
    <div className="otp-page">
      <div className="otp-card">
        <h1 className="otp-title">OTP System</h1>

        <input
          type="text"
          placeholder="Enter User ID"
          value={userId}
          onChange={(e) => setUserId(e.target.value)}
          className="otp-input"
        />

        <button
          onClick={handleGenerateOtp}
          disabled={loading}
          className="otp-button generate-btn"
        >
          {loading ? "Generating..." : "Generate OTP"}
        </button>

        <input
          type="text"
          placeholder="Enter OTP"
          value={otp}
          onChange={(e) => setOtp(e.target.value)}
          className="otp-input"
        />

        <button
          onClick={handleValidateOtp}
          className="otp-button validate-btn"
        >
          Validate OTP
        </button>
      </div>
    </div>
  );
};

export default OtpForm;
